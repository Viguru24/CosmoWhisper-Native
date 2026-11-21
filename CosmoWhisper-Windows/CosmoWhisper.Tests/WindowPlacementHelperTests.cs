using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using CosmoWhisper.Helpers;
using Xunit;

namespace CosmoWhisper.Tests
{
    public class WindowPlacementHelperTests
    {
        [Theory]
        [InlineData(false, true, false, WindowState.Normal, false, false, DashboardToggleAction.CreateAndShow)]
        [InlineData(true, true, false, WindowState.Normal, false, false, DashboardToggleAction.CreateAndShow)]
        [InlineData(true, false, false, WindowState.Normal, false, false, DashboardToggleAction.ShowAndFocus)]
        [InlineData(true, false, false, WindowState.Minimized, false, false, DashboardToggleAction.ShowAndFocus)]
        [InlineData(true, false, true, WindowState.Minimized, false, false, DashboardToggleAction.ShowAndFocus)]
        [InlineData(true, false, true, WindowState.Normal, false, false, DashboardToggleAction.ShowAndFocus)]
        [InlineData(true, false, true, WindowState.Normal, true, true, DashboardToggleAction.ShowAndFocus)]
        [InlineData(true, false, true, WindowState.Normal, true, false, DashboardToggleAction.Hide)]
        [InlineData(true, false, true, WindowState.Maximized, true, false, DashboardToggleAction.Hide)]
        public void DecideDashboardToggleAction_HandlesAllLifecycleAndVisibilityStates(
            bool hasInstance,
            bool isClosed,
            bool isVisible,
            WindowState state,
            bool isOnScreen,
            bool isObscured,
            DashboardToggleAction expected)
        {
            var actual = WindowPlacementHelper.DecideDashboardToggleAction(
                hasInstance, isClosed, isVisible, state, isOnScreen, isObscured);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PhysicalToDip_ConvertsScaledPrimaryAndSecondaryMonitorsAccurately()
        {
            var primaryPhys = new Rectangle(0, 0, 2560, 1400);
            var primaryDip = WindowPlacementHelper.PhysicalToDip(primaryPhys, 1.5, 1.5);

            Assert.Equal(0, primaryDip.Left, precision: 2);
            Assert.Equal(0, primaryDip.Top, precision: 2);
            Assert.Equal(2560.0 / 1.5, primaryDip.Width, precision: 2);
            Assert.Equal(1400.0 / 1.5, primaryDip.Height, precision: 2);

            var secondaryPhys = new Rectangle(2560, 104, 1920, 1080);
            var secondaryDip = WindowPlacementHelper.PhysicalToDip(secondaryPhys, 1.5, 1.5);

            Assert.Equal(2560.0 / 1.5, secondaryDip.Left, precision: 2);
            Assert.Equal(104.0 / 1.5, secondaryDip.Top, precision: 2);
            Assert.Equal(1920.0 / 1.5, secondaryDip.Width, precision: 2);
            Assert.Equal(1080.0 / 1.5, secondaryDip.Height, precision: 2);
        }

        [Fact]
        public void PhysicalToDip_FallsBackToUnityScaleOnInvalidDpi()
        {
            var rect = new Rectangle(100, 200, 1920, 1040);
            var dip = WindowPlacementHelper.PhysicalToDip(rect, 0, double.NaN);

            Assert.Equal(new Rect(100, 200, 1920, 1040), dip);
        }

        [Fact]
        public void ComputeSafeWindowPosition_PreservesOnScreenPosition()
        {
            var workAreas = new List<Rect>
            {
                new Rect(0, 0, 1706, 933),
                new Rect(1706, 69, 1280, 720)
            };

            var current = new Rect(300, 100, 1100, 760);
            var pos = WindowPlacementHelper.ComputeSafeWindowPosition(current, workAreas);

            Assert.Equal(300, pos.X);
            Assert.Equal(100, pos.Y);
        }

        [Fact]
        public void ComputeSafeWindowPosition_RecoversOffScreenDisconnectedMonitorToPreferredMonitor()
        {
            var primary = new Rect(0, 0, 1706, 933);
            var workAreas = new List<Rect> { primary };

            // Previously saved on a disconnected second monitor
            var offScreen = new Rect(2600, 120, 1100, 760);
            Assert.False(WindowPlacementHelper.IsWindowRectOnAnyWorkArea(offScreen, workAreas));

            var pos = WindowPlacementHelper.ComputeSafeWindowPosition(offScreen, workAreas, primary);

            Assert.Equal((1706 - 1100) / 2.0, pos.X, precision: 2);
            Assert.Equal((933 - 760) / 2.0, pos.Y, precision: 2);
        }

        [Fact]
        public void ComputeSafeWindowPosition_RecoversMinimizedAndNaNCoordinatesOntoPreferredMonitor()
        {
            var primary = new Rect(0, 0, 2560, 1400);
            var secondary = new Rect(2560, 104, 1920, 1080);
            var workAreas = new List<Rect> { primary, secondary };

            var minimized = new Rect(-32000, -32000, 1100, 760);
            var posMin = WindowPlacementHelper.ComputeSafeWindowPosition(minimized, workAreas, preferredWorkAreaDip: secondary);
            Assert.Equal(2560 + (1920 - 1100) / 2.0, posMin.X, precision: 2);
            Assert.Equal(104 + (1080 - 760) / 2.0, posMin.Y, precision: 2);

            var nanRect = new Rect(double.NaN, double.NaN, 1100, 760);
            var posNan = WindowPlacementHelper.ComputeSafeWindowPosition(nanRect, workAreas, preferredWorkAreaDip: primary);
            Assert.Equal((2560 - 1100) / 2.0, posNan.X, precision: 2);
            Assert.Equal((1400 - 760) / 2.0, posNan.Y, precision: 2);
        }

        [Fact]
        public void ComputeSafeWindowPosition_RecoversUnreachableCaptionAboveTopEdge()
        {
            var primary = new Rect(0, 0, 1920, 1040);
            var workAreas = new List<Rect> { primary };

            // Caption bar is 200px above the top of the screen
            var captionOffTop = new Rect(400, -200, 1100, 760);
            Assert.False(WindowPlacementHelper.IsWindowRectOnAnyWorkArea(captionOffTop, workAreas));

            var pos = WindowPlacementHelper.ComputeSafeWindowPosition(captionOffTop, workAreas, primary);
            Assert.True(pos.Y >= primary.Top);
        }

        [Fact]
        public void ComputeSafeWindowPosition_ClampsTopLeftWhenWindowExceedsSmallScreen()
        {
            var smallLaptop = new Rect(0, 0, 1024, 680);
            var workAreas = new List<Rect> { smallLaptop };

            var offScreen = new Rect(5000, 5000, 1100, 760);
            var pos = WindowPlacementHelper.ComputeSafeWindowPosition(offScreen, workAreas, smallLaptop);

            Assert.Equal(0, pos.X);
            Assert.Equal(0, pos.Y);
        }

        [Fact]
        public void IsRectSubstantiallyCovered_DistinguishesFullOccluderFromSmallOverlay()
        {
            var dashboard = new Rect(694, 359, 1100, 760);

            // Maximized browser window covering dashboard -> obscured
            var maximizedBrowser = new Rect(0, 0, 2560, 1400);
            Assert.True(WindowPlacementHelper.IsRectSubstantiallyCovered(dashboard, new[] { maximizedBrowser }));

            // Small corner overlay overlapping <5% -> NOT obscured
            var smallToast = new Rect(1650, 1020, 200, 100);
            Assert.False(WindowPlacementHelper.IsRectSubstantiallyCovered(dashboard, new[] { smallToast }));

            // Disjoint window on secondary monitor -> NOT obscured
            var otherMonitorApp = new Rect(2600, 120, 1600, 900);
            Assert.False(WindowPlacementHelper.IsRectSubstantiallyCovered(dashboard, new[] { otherMonitorApp }));

            // Dialog centered over dashboard covering >=15% area -> obscured
            var centeredModal = new Rect(1000, 550, 500, 400);
            Assert.True(WindowPlacementHelper.IsRectSubstantiallyCovered(dashboard, new[] { centeredModal }));
        }
    }
}
