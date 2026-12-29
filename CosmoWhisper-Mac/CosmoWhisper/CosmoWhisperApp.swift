import SwiftUI
import AppKit

@main
struct CosmoWhisperApp: App {
    @NSApplicationDelegateAdaptor(AppDelegate.self) var appDelegate
    @StateObject private var store = StoreManager.shared

    var body: some Scene {
        WindowGroup("CosmoWhisper") {
            DashboardView()
                .environmentObject(store)
                .frame(minWidth: 1000, minHeight: 700)
        }
        .windowResizability(.contentMinSize)

        Settings {
            DashboardView()
                .environmentObject(store)
                .frame(minWidth: 1000, minHeight: 700)
        }
    }
}

@MainActor
class AppDelegate: NSObject, NSApplicationDelegate {
    var statusItem: NSStatusItem?
    
    func applicationDidFinishLaunching(_ notification: Notification) {
        #if DEBUG
        if let flagIndex = CommandLine.arguments.firstIndex(of: "--render-screenshots"),
           flagIndex + 1 < CommandLine.arguments.count {
            let outputDir = CommandLine.arguments[flagIndex + 1]
            NSApp.setActivationPolicy(.regular)
            ScreenshotCaptureRunner.renderAll(to: outputDir)
            return
        }
        #endif
        NSApp.setActivationPolicy(.regular)
        setupMenuBar()
        WindowManager.shared.setup(recorder: AudioRecorder.shared)
        // Permissions are explained in onboarding; never prompt unprompted on launch.
        // --- 5. GOSSIP & ONBOARDING RESET MIGRATION (Final v1.0 Release) ---
        // User request: Gossip off, log cleared, and onboarding+hints enabled for the final build.
        if !UserDefaults.standard.bool(forKey: "final_release_v1") {
            LogManager.shared.log("🚀 FINAL RELEASE MIGRATION: Resetting settings for clean first run.")
            UserDefaults.standard.set(false, forKey: "enableGossip")
            UserDefaults.standard.removeObject(forKey: "recentTranscriptions")
            UserDefaults.standard.set(false, forKey: "hasCompletedOnboarding")
            UserDefaults.standard.set(true, forKey: "showHints")
            UserDefaults.standard.set(true, forKey: "final_release_v1")
        }
        warmupSystem()
        
        NotificationCenter.default.addObserver(self, selector: #selector(openSettings), name: NSNotification.Name("OpenDashboard"), object: nil)
    }
    
    func warmupSystem() {
        LogManager.shared.log("CosmoWhisper Warming Up (Backgrounded)...")
        
        // Instant UI Appearance
        DispatchQueue.main.async {
            LogManager.shared.log("AppDelegate: Triggering initial windows show...")
            WindowManager.shared.showWidget()
        }
        
        // Heavy lifting in background
        Task.detached(priority: .background) {
            let _ = await AIService.shared
            let _ = await AudioRecorder.shared
            let _ = await InputController.shared
            let _ = await CommandController.shared
            
            // Pre-initialize audio hardware
            await AIService.shared.warmUp()
            
        }
    }
    
    func setupMenuBar() {
        statusItem = NSStatusBar.system.statusItem(withLength: NSStatusItem.variableLength)
        if let button = statusItem?.button {
            button.image = NSImage(systemSymbolName: "microphone.fill", accessibilityDescription: "CosmoWhisper")
            button.action = #selector(menuBarAction)
            button.target = self
        }
        
        let menu = NSMenu()
        let count = UserDefaults.standard.integer(forKey: "transcriptionCount")
        let infoItem = NSMenuItem(title: "Transcriptions: \(count)", action: nil, keyEquivalent: "")
        infoItem.isEnabled = false
        menu.addItem(infoItem)
        menu.addItem(NSMenuItem.separator())
        
        let styleMenu = NSMenu()
        let currentStyle = UserDefaults.standard.string(forKey: "aiPersonality") ?? "balanced"
        let styles = [
            ("All Raw", "literal"),
            ("Straight Talk", "concise"),
            ("The Sweet Spot", "balanced"),
            ("Storyteller", "detailed")
        ]
        
        for (name, tag) in styles {
            let item = NSMenuItem(title: name, action: #selector(changeWritingStyle(_:)), keyEquivalent: "")
            item.representedObject = tag
            item.state = (currentStyle == tag) ? .on : .off
            item.target = self
            styleMenu.addItem(item)
        }
        
        let styleSelectionItem = NSMenuItem(title: "Writing Style", action: nil, keyEquivalent: "")
        styleSelectionItem.submenu = styleMenu
        menu.addItem(styleSelectionItem)
        menu.addItem(NSMenuItem.separator())
        
        menu.addItem(NSMenuItem(title: "Open Dashboard", action: #selector(openSettings), keyEquivalent: ","))
        menu.addItem(NSMenuItem(title: "Show Widget", action: #selector(showWidget), keyEquivalent: "w"))
        menu.addItem(NSMenuItem.separator())
        menu.addItem(NSMenuItem(title: "Quit CosmoWhisper", action: #selector(NSApplication.terminate(_:)), keyEquivalent: "q"))
        
        statusItem?.menu = menu
    }
    
    @objc func changeWritingStyle(_ sender: NSMenuItem) {
        if let styleTag = sender.representedObject as? String {
            UserDefaults.standard.set(styleTag, forKey: "aiPersonality")
            setupMenuBar()
        }
    }
    
    @objc func showWidget() {
        WindowManager.shared.showWidget()
    }
    
    @objc func menuBarAction() {
        openSettings()
    }
    
    @objc func openSettings() {
        NSApp.activate(ignoringOtherApps: true)
        if let window = NSApp.windows.first(where: { $0.title == "CosmoWhisper" }) {
            window.makeKeyAndOrderFront(nil)
        } else {
            WindowManager.shared.showDashboard()
        }
    }
}

struct VisualEffectView: NSViewRepresentable {
    var material: NSVisualEffectView.Material
    var blendingMode: NSVisualEffectView.BlendingMode
    
    func makeNSView(context: Context) -> NSVisualEffectView {
        let view = NSVisualEffectView()
        view.material = material
        view.blendingMode = blendingMode
        view.state = .active
        return view
    }
    
    func updateNSView(_ nsView: NSVisualEffectView, context: Context) {
        nsView.material = material
        nsView.blendingMode = blendingMode
    }
}

#if DEBUG
@MainActor
private enum ScreenshotCaptureRunner {
    static func renderAll(to outputDir: String) {
        let fm = FileManager.default
        let outURL = URL(fileURLWithPath: outputDir, isDirectory: true)
        try? fm.createDirectory(at: outURL, withIntermediateDirectories: true)

        seedDemoDefaults()
        InputController.shared.isAutomationTrusted = true

        let screens: [(tab: String, filename: String)] = [
            ("dashboard", "01_overview_dictation.png"),
            ("commands", "02_magic_spells.png"),
            ("vocab", "03_vocabulary_corrections.png"),
            ("settings", "04_settings_shortcuts.png"),
            ("narration", "05_narration_and_themes.png"),
            ("premium", "06_premium_privacy.png")
        ]

        let logicalSize = NSSize(width: 1440, height: 900)

        for screen in screens {
            let rootView = DashboardView(initialTab: screen.tab, screenshotDemoMode: true)
                .environmentObject(StoreManager.shared)
                .frame(width: logicalSize.width, height: logicalSize.height)
                .preferredColorScheme(.dark)

            let hostingView = NSHostingView(rootView: rootView)
            hostingView.frame = NSRect(origin: .zero, size: logicalSize)

            let window = NSWindow(
                contentRect: NSRect(origin: .zero, size: logicalSize),
                styleMask: [.borderless],
                backing: .buffered,
                defer: false
            )
            window.appearance = NSAppearance(named: .darkAqua)
            window.backgroundColor = NSColor(calibratedRed: 10.0 / 255.0, green: 14.0 / 255.0, blue: 24.0 / 255.0, alpha: 1.0)
            window.contentView = hostingView
            window.orderBack(nil)

            RunLoop.main.run(until: Date().addingTimeInterval(0.75))
            hostingView.layoutSubtreeIfNeeded()
            hostingView.displayIfNeeded()

            guard let rep = NSBitmapImageRep(
                bitmapDataPlanes: nil,
                pixelsWide: 2880,
                pixelsHigh: 1800,
                bitsPerSample: 8,
                samplesPerPixel: 4,
                hasAlpha: true,
                isPlanar: false,
                colorSpaceName: .deviceRGB,
                bytesPerRow: 0,
                bitsPerPixel: 0
            ) else {
                fputs("ERROR: Failed to allocate bitmap rep for \(screen.filename)\n", stderr)
                window.close()
                exit(1)
            }
            rep.size = logicalSize
            hostingView.cacheDisplay(in: hostingView.bounds, to: rep)

            guard let pngData = rep.representation(using: .png, properties: [:]) else {
                fputs("ERROR: Failed to encode PNG for \(screen.filename)\n", stderr)
                window.close()
                exit(1)
            }

            let fileURL = outURL.appendingPathComponent(screen.filename)
            do {
                try pngData.write(to: fileURL)
                print("CAPTURED \(screen.filename) (\(pngData.count) bytes)")
            } catch {
                fputs("ERROR: Failed to write \(fileURL.path): \(error)\n", stderr)
                window.close()
                exit(1)
            }

            window.close()
        }

        exit(0)
    }

    private static func seedDemoDefaults() {
        let defaults = UserDefaults.standard
        defaults.set(true, forKey: "final_release_v1")
        defaults.set(true, forKey: "hasCompletedOnboarding")
        defaults.set(false, forKey: "showHints")
        defaults.set(false, forKey: "isSidebarCollapsed")
        defaults.set(142, forKey: "transcriptionCount")
        defaults.set("Cosmos", forKey: "selectedTheme")
        defaults.set(0.65, forKey: "micSensitivity")
        defaults.set(true, forKey: "restoreClipboard")
        defaults.set("CosmoWhisper, SwiftUI, StoreKit, macOS, Q4 Roadmap, Kubernetes", forKey: "customVocabulary")

        let demoReplacements: [ReplacementItem] = [
            ReplacementItem(trigger: "my email", value: "hello@cosmowhisper.com"),
            ReplacementItem(trigger: "meeting link", value: "https://meet.example.com/standup"),
            ReplacementItem(trigger: "sign off", value: "Best regards,\nAlex Morgan")
        ]
        if let encoded = try? JSONEncoder().encode(demoReplacements) {
            defaults.set(encoded, forKey: "replacementsJSON_v3")
        }
    }
}
#endif
