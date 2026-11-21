using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using CosmoWhisper.Managers;
using CosmoWhisper.Interfaces;
using CosmoWhisper.Services;
using CosmoWhisper.Helpers;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;
using Brush = System.Windows.Media.Brush;
using CosmoWhisper.ViewModels;


namespace CosmoWhisper
{
    public partial class WidgetWindow : Window
    {
        private readonly List<System.Windows.Shapes.Rectangle> _bars = new();
        private readonly Random _rnd = new();
        private readonly HotKeyManager _hotKeyManager = new();
        private readonly MouseButtonManager _mouseButtonManager = new();
        public static DashboardWindow? _dashboard;
        private readonly SolidColorBrush _cachedWhiteBrush;
        private readonly SolidColorBrush _cachedGreenBrush;
        private readonly SolidColorBrush _orbMainBrush = new(Color.FromRgb(0, 122, 255));
        private readonly SolidColorBrush _orbGlowBrush = new(Color.FromRgb(0, 122, 255));
        private readonly SolidColorBrush _satelliteBrush = new(Color.FromRgb(0, 122, 255));

        private Action? _hotKeyPressedHandler;
        private Action? _hotKeyReleasedHandler;
        private Action? _mousePressedHandler;
        private Action? _mouseReleasedHandler;
        private Action? _preferencesUpdatedHandler;
        private CancellationTokenSource? _hintRestoreCts;
        private CancellationTokenSource? _savePositionCts;
        private string _baseHotkeyHint = "Double-click to dictate";
        
        private readonly ILogger _logger;
        private readonly IColorProvider _colorProvider;
        private readonly Services.AnimationService _animationService;
        private readonly WidgetViewModel _viewModel;

        private double _sinePhase = 0.0;
        private double _currentAmplitude = 2.0;
        private System.Threading.Timer? _sineAnimTimer;
        private readonly System.Diagnostics.Stopwatch _visualizerThrottle = System.Diagnostics.Stopwatch.StartNew();
        private const int VisualizerFpsLimit = 16; // ~60fps

        public WidgetWindow(
            WidgetViewModel viewModel,
            ILogger logger,
            IColorProvider colorProvider,
            Services.AnimationService animationService)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _logger = logger;
            _colorProvider = colorProvider;
            _animationService = animationService;
            
            DataContext = _viewModel;

            _cachedWhiteBrush = new SolidColorBrush(Colors.White) { Opacity = 0.8 };
            if (_cachedWhiteBrush.CanFreeze) _cachedWhiteBrush.Freeze();

            _cachedGreenBrush = new SolidColorBrush(Color.FromRgb(50, 215, 75));
            if (_cachedGreenBrush.CanFreeze) _cachedGreenBrush.Freeze();

            OrbMain.Fill = _orbMainBrush;
            OrbGlow.Fill = _orbGlowBrush;
            SatelliteOrb.Fill = _satelliteBrush;

            this.SourceInitialized += (s, e) =>
            {
                // Set gear color based on build type/mode
                if (PreferenceManager.Shared.IsDevMode) GearIcon.Fill = Brushes.Orange;
                else if (!PreferenceManager.Shared.Preferences.IsStoreVersion) GearIcon.Fill = _cachedGreenBrush;
                else GearIcon.Fill = Brushes.Gray;

                _hotKeyManager.Register(this, PreferenceManager.Shared.Preferences.VirtualKey);
                _mouseButtonManager.Register(PreferenceManager.Shared.Preferences.MouseButton);
                UpdateTopmostState();
            };

            this.Deactivated += (s, e) => UpdateTopmostState();
            this.Loaded += (s, e) => 
            {
                LoadPosition();
                _baseHotkeyHint = TxtHotkeyHint.Text;
                this.LocationChanged += (s2, e2) => ScheduleSavePosition();
                _animationService.StartIdleAnimations(this);
            };

            ApplyWidgetTransparency();

            foreach (var child in VisualizerPanel.Children)
            {
                if (child is System.Windows.Shapes.Rectangle rect) _bars.Add(rect);
            }

            WireEvents();
        }

        private void WireEvents()
        {
            AudioRecorder.Shared.IsRecordingChanged += OnIsRecordingChanged;
            AudioRecorder.Shared.AudioLevelChanged += OnAudioLevelChanged;
            AudioRecorder.Shared.TranscriptionReceived += OnTranscriptionReceived;
            AudioRecorder.Shared.TranscriptionSourceReceived += OnTranscriptionSourceReceived;
            AudioRecorder.Shared.ErrorOccurred += OnErrorOccurred;
            CommandController.Shared.CommandExecuted += OnCommandExecuted;

            _hotKeyPressedHandler = () => { if (!_viewModel.IsRecording) _viewModel.ToggleRecording(); };
            _hotKeyReleasedHandler = () => { if (_viewModel.IsRecording) _viewModel.ToggleRecording(); };
            _mousePressedHandler = () => { if (!_viewModel.IsRecording) _viewModel.ToggleRecording(); };
            _mouseReleasedHandler = () => { if (_viewModel.IsRecording) _viewModel.ToggleRecording(); };

            _hotKeyManager.KeyPressed += _hotKeyPressedHandler;
            _hotKeyManager.KeyReleased += _hotKeyReleasedHandler;
            _mouseButtonManager.ButtonPressed += _mousePressedHandler;
            _mouseButtonManager.ButtonReleased += _mouseReleasedHandler;

            _preferencesUpdatedHandler = () =>
            {
                if (!this.IsLoaded) return;
                Dispatcher.BeginInvoke(() => {
                    var p = PreferenceManager.Shared.Preferences;
                    _hotKeyManager.Register(this, p.VirtualKey);
                    _mouseButtonManager.Register(p.MouseButton);
                    ApplyWidgetTransparency();
                });
            };
            PreferenceManager.Shared.PreferencesUpdated += _preferencesUpdatedHandler;

            this.Closed += (s, e) => {
                _savePositionCts?.Cancel();
                _savePositionCts?.Dispose();
                _hintRestoreCts?.Cancel();
                _hintRestoreCts?.Dispose();
                SavePosition();

                AudioRecorder.Shared.IsRecordingChanged -= OnIsRecordingChanged;
                AudioRecorder.Shared.AudioLevelChanged -= OnAudioLevelChanged;
                AudioRecorder.Shared.TranscriptionReceived -= OnTranscriptionReceived;
                AudioRecorder.Shared.TranscriptionSourceReceived -= OnTranscriptionSourceReceived;
                AudioRecorder.Shared.ErrorOccurred -= OnErrorOccurred;
                CommandController.Shared.CommandExecuted -= OnCommandExecuted;

                if (_hotKeyPressedHandler != null) _hotKeyManager.KeyPressed -= _hotKeyPressedHandler;
                if (_hotKeyReleasedHandler != null) _hotKeyManager.KeyReleased -= _hotKeyReleasedHandler;
                if (_mousePressedHandler != null) _mouseButtonManager.ButtonPressed -= _mousePressedHandler;
                if (_mouseReleasedHandler != null) _mouseButtonManager.ButtonReleased -= _mouseReleasedHandler;
                if (_preferencesUpdatedHandler != null) PreferenceManager.Shared.PreferencesUpdated -= _preferencesUpdatedHandler;

                _hotKeyManager.Dispose();
                _mouseButtonManager.Dispose();
                _sineAnimTimer?.Dispose();
            };
        }

        private void OnIsRecordingChanged(bool isRecording)
        {
            _viewModel.IsRecording = isRecording;
            Dispatcher.BeginInvoke(() =>
            {
                if (isRecording)
                {
                    UpdateTopmostState();
                    VisualizerPanel.Visibility = Visibility.Collapsed;
                    SineWaveCanvas.Visibility = Visibility.Visible;
                    _currentAmplitude = 2.0;

                    _sineAnimTimer?.Dispose();
                    _sineAnimTimer = new System.Threading.Timer(_ =>
                    {
                        _sinePhase += 0.18;
                        Dispatcher.BeginInvoke(() => _animationService.DrawSineWave(SineWaveCanvas, SineWavePath, SineWaveGlow, _sinePhase, _currentAmplitude));
                    }, null, 0, 33);

                    _animationService.StartRecordingAnimations(this);
                    SetTheme(Colors.White, "");
                    _animationService.SetSatelliteSpeed(this, 2.0);
                }
                else
                {
                    _sineAnimTimer?.Dispose();
                    _sineAnimTimer = null;
                    _animationService.StopThinkingAnimations(this);
                    _animationService.StartIdleAnimations(this);
                    SineWaveCanvas.Visibility = Visibility.Collapsed;
                    VisualizerPanel.Visibility = Visibility.Visible;
                    SetTheme(Color.FromRgb(0, 122, 255), ""); 
                    _animationService.SetSatelliteSpeed(this, 1.0);
                    ResetBars();
                }
            });
        }

        public void UpdateVolumeIndicator(float normalized)
        {
            _currentAmplitude = normalized;
            Dispatcher.BeginInvoke(new Action(() =>
            {
                float scale = 1.0f + (normalized * 0.4f);
                OrbScale.ScaleX = scale;
                OrbScale.ScaleY = scale;
                foreach (var bar in _bars)
                {
                    bar.Height = Math.Max(4, normalized * 30 * (_rnd.NextDouble() * 0.5 + 0.5));
                    bar.Fill = _cachedWhiteBrush;
                }
            }));
        }

        private void OnAudioLevelChanged(float db)
        {
            if (_visualizerThrottle.ElapsedMilliseconds < VisualizerFpsLimit) return;
            _visualizerThrottle.Restart();

            float minDb = -80;
            float sensitivityFactor = (float)AudioRecorder.Shared.Sensitivity * 2.0f;
            float normalized = (db - minDb) / (0 - minDb);
            normalized *= sensitivityFactor;
            if (normalized < 0) normalized = 0;
            if (normalized > 1) normalized = 1;
            UpdateVolumeIndicator(normalized);
        }

        private void OnTranscriptionReceived(string text)
        {
            Dispatcher.BeginInvoke(new Action(async () =>
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    ResetOrbToIdle();
                    return;
                }

                if (text.Contains("Thinking"))
                {
                    SineWaveCanvas.Visibility = Visibility.Collapsed;
                    _sineAnimTimer?.Dispose();
                    _sineAnimTimer = null;
                    ThinkingDotsPanel.Visibility = Visibility.Visible;
                    _animationService.StartThinkingAnimations(this);
                    ThinkingAura.Opacity = 1;
                    _animationService.SetSatelliteSpeed(this, 3.5); // Fast orbit for thinking
                    SetTheme(Color.FromRgb(245, 158, 11), ""); // Warm Amber for thinking (No-Purple compliance)
                }
                else
                {
                    _animationService.StopThinkingAnimations(this);
                    ThinkingDotsPanel.Visibility = Visibility.Collapsed;
                    ThinkingAura.Opacity = 0;
                    SetTheme(Color.FromRgb(0, 122, 255), "");

                    if (!AudioRecorder.Shared.IsRecording)
                    {
                        var colorAnim = new ColorAnimation(Colors.Cyan, TimeSpan.FromMilliseconds(200)) { AutoReverse = true };
                        OrbMain.Fill.BeginAnimation(SolidColorBrush.ColorProperty, colorAnim);
                    }
                }
                await Task.Delay(2000);
            }));
        }

        private void OnTranscriptionSourceReceived(string source, long timeMs)
        {
            Dispatcher.BeginInvoke(new Action(async () =>
            {
                _hintRestoreCts?.Cancel();
                _hintRestoreCts?.Dispose();
                _hintRestoreCts = new CancellationTokenSource();
                var token = _hintRestoreCts.Token;

                string icon = source.Contains("Local") ? "🏠" : "☁️";
                TxtHotkeyHint.Text = $"{icon} {source}: {timeMs}ms";
                TxtHotkeyHint.Opacity = 1.0;
                TxtHotkeyHint.Foreground = source.Contains("Local") ? Brushes.Cyan : Brushes.White;

                if (source.Contains("Local"))
                {
                    var colorAnim = new ColorAnimation(Colors.Cyan, TimeSpan.FromMilliseconds(300)) { AutoReverse = true };
                    _orbMainBrush.BeginAnimation(SolidColorBrush.ColorProperty, colorAnim);
                }

                try
                {
                    await Task.Delay(3000, token);
                }
                catch (OperationCanceledException)
                {
                    return;
                }

                TxtHotkeyHint.Text = _baseHotkeyHint;
                TxtHotkeyHint.Opacity = 0.3;
                TxtHotkeyHint.Foreground = Brushes.White;
            }));
        }

        private void OnCommandExecuted()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                _animationService.BeginRipple(this);
                var colorAnim = new ColorAnimation(Colors.Gold, TimeSpan.FromMilliseconds(200)) { AutoReverse = true };
                _orbGlowBrush.BeginAnimation(SolidColorBrush.ColorProperty, colorAnim);
            }));
        }

        private void OnErrorOccurred(string error)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                SetTheme(Colors.OrangeRed, "Error: " + error);
                Task.Delay(3000).ContinueWith(_ => Dispatcher.BeginInvoke(new Action(() => ResetOrbToIdle())));
            }));
        }

        private void ResetOrbToIdle()
        {
            SetTheme(Color.FromRgb(0, 122, 255), ""); 
            if (TxtStatus != null)
            {
                TxtStatus.Text = "Ready";
                TxtStatus.Visibility = Visibility.Collapsed;
            }
        }

        private void SetTheme(Color color, string statusText)
        {
            _orbMainBrush.BeginAnimation(SolidColorBrush.ColorProperty, null);
            _orbGlowBrush.BeginAnimation(SolidColorBrush.ColorProperty, null);
            _satelliteBrush.BeginAnimation(SolidColorBrush.ColorProperty, null);

            _orbMainBrush.Color = color;
            _orbGlowBrush.Color = color;
            _satelliteBrush.Color = color;

            OrbMain.Fill = _orbMainBrush;
            OrbGlow.Fill = _orbGlowBrush;
            SatelliteOrb.Fill = _satelliteBrush;

            // Only show status text if it's an error or important notification (not normal states like Thinking/Ready)
            if (!string.IsNullOrEmpty(statusText) && TxtStatus != null)
            {
                TxtStatus.Text = statusText;
                TxtStatus.Visibility = Visibility.Visible;
            }
            else if (TxtStatus != null && string.IsNullOrEmpty(statusText))
            {
                TxtStatus.Visibility = Visibility.Collapsed;
            }
        }

        public void ApplyWidgetTransparency()
        {
            double opacity = PreferenceManager.Shared.Preferences.WidgetOpacity;
            this.Opacity = opacity;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;

        public void UpdateTopmostState()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    this.Topmost = false;
                    this.Topmost = true;

                    var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
                    if (hwnd != IntPtr.Zero)
                    {
                        SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Failed to update topmost state: {ex.Message}");
                }
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private async void ScheduleSavePosition()
        {
            _savePositionCts?.Cancel();
            _savePositionCts?.Dispose();
            _savePositionCts = new CancellationTokenSource();
            var token = _savePositionCts.Token;

            try
            {
                await Task.Delay(400, token);
                SavePosition();
            }
            catch (OperationCanceledException) { }
        }

        private void SavePosition()
        {
            _viewModel.SaveWidgetPosition(this.Left, this.Top);
        }


        private void LoadPosition()
        {
            var p = PreferenceManager.Shared.Preferences;
            double left = p.WidgetLeft;
            double top = p.WidgetTop;

            double screenLeft = SystemParameters.VirtualScreenLeft;
            double screenTop = SystemParameters.VirtualScreenTop;
            double screenWidth = SystemParameters.VirtualScreenWidth;
            double screenHeight = SystemParameters.VirtualScreenHeight;

            // If the saved position is completely off-screen, reset to safe defaults
            if (left < screenLeft || left > (screenLeft + screenWidth - 50) ||
                top < screenTop || top > (screenTop + screenHeight - 50))
            {
                left = 100;
                top = 100;
                
                // Save corrected bounds immediately to prevent repeat occurrences on hard crashes
                _viewModel.SaveWidgetPosition(left, top);
            }

            this.Left = left;
            this.Top = top;
        }

        private void ResetBars()
        {
            foreach (var bar in _bars) bar.Height = 4;
        }

        public static void AttachDashboard(DashboardWindow dashboard)
        {
            _dashboard = dashboard;
            dashboard.Closed += (s, e) =>
            {
                if (ReferenceEquals(_dashboard, dashboard))
                {
                    _dashboard = null;
                }
            };
        }

        private DashboardWindow CreateDashboardWindow()
        {
            var dashboard = new DashboardWindow();
            AttachDashboard(dashboard);
            return dashboard;
        }

        public void ShowDashboard()
        {
            try
            {
                if (_dashboard == null || _dashboard.IsClosed)
                {
                    _dashboard = CreateDashboardWindow();
                }

                _dashboard.ShowAndFocus(this);
                UpdateTopmostState();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Widget] Failed to show Dashboard");
                DashboardWindow.LogCrash($"ShowDashboard failed: {ex}");
                try
                {
                    _dashboard = CreateDashboardWindow();
                    _dashboard.ShowAndFocus(this);
                    UpdateTopmostState();
                }
                catch (Exception recoveryEx)
                {
                    _logger.LogError(recoveryEx, "[Widget] Dashboard recovery failed");
                    DashboardWindow.LogCrash($"ShowDashboard recovery failed: {recoveryEx}");
                }
            }
        }

        public void ToggleDashboard()
        {
            try
            {
                bool hasInstance = _dashboard != null;
                bool isClosed = _dashboard?.IsClosed ?? true;
                bool isVisible = hasInstance && !isClosed && _dashboard!.IsVisible;
                WindowState state = hasInstance && !isClosed ? _dashboard!.WindowState : WindowState.Normal;
                bool isOnScreen = isVisible && state != WindowState.Minimized && _dashboard!.IsCurrentlyOnScreen(this);
                bool isObscured = isVisible && state != WindowState.Minimized && WindowPlacementHelper.IsWindowSubstantiallyObscured(_dashboard!, this);

                var action = WindowPlacementHelper.DecideDashboardToggleAction(
                    hasInstance, isClosed, isVisible, state, isOnScreen, isObscured);

                _logger.LogInformation(
                    $"[Widget] ToggleDashboard -> {action} (hasInstance={hasInstance}, isClosed={isClosed}, visible={isVisible}, state={state}, onScreen={isOnScreen}, obscured={isObscured})");

                switch (action)
                {
                    case DashboardToggleAction.CreateAndShow:
                        _dashboard = CreateDashboardWindow();
                        _dashboard.ShowAndFocus(this);
                        break;

                    case DashboardToggleAction.ShowAndFocus:
                        _dashboard!.ShowAndFocus(this);
                        break;

                    case DashboardToggleAction.Hide:
                        _dashboard!.Hide();
                        break;
                }

                UpdateTopmostState();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Widget] Failed to toggle Dashboard");
                DashboardWindow.LogCrash($"ToggleDashboard failed: {ex}");
                try
                {
                    _dashboard = CreateDashboardWindow();
                    _dashboard.ShowAndFocus(this);
                    UpdateTopmostState();
                }
                catch (Exception recoveryEx)
                {
                    _logger.LogError(recoveryEx, "[Widget] Dashboard toggle recovery failed");
                    DashboardWindow.LogCrash($"ToggleDashboard recovery failed: {recoveryEx}");
                }
            }
        }

        private bool IsClickInsideInteractiveControl(DependencyObject? source)
        {
            var gearContainer = GearBg?.Parent as DependencyObject;
            var current = source;
            while (current != null)
            {
                if (ReferenceEquals(current, MicControl) ||
                    ReferenceEquals(current, GearBg) ||
                    ReferenceEquals(current, GearIcon) ||
                    (gearContainer != null && ReferenceEquals(current, gearContainer)))
                {
                    return true;
                }

                current = current is Visual || current is System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return false;
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.Handled || e.ChangedButton != MouseButton.Left || e.ButtonState != MouseButtonState.Pressed)
            {
                return;
            }

            if (IsClickInsideInteractiveControl(e.OriginalSource as DependencyObject))
            {
                return;
            }

            try
            {
                DragMove();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"[Widget] DragMove skipped: {ex.Message}");
            }
        }

        private void MicControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            _viewModel.ToggleRecording();
        }

        private void Gear_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            ToggleDashboard();
        }

        private void Gear_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Right click logic: Open Confirm Exit Dialog
            e.Handled = true; 
            var exitWindow = new Views.ConfirmExitWindow();
            exitWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            exitWindow.Topmost = true;
            
            if (exitWindow.ShowDialog() == true || exitWindow.ConfirmedExit)
            {
                _logger.LogInformation("User confirmed exit. Shutting down application.");
                App.IsShuttingDown = true;
                System.Windows.Application.Current.Shutdown();
            }
        }
    }
}
