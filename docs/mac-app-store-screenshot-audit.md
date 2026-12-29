# CosmoWhisper Mac App Store — Screenshot Audit & Fresh Capture Plan

- **Audit Date:** 2026-12-29
- **Audited Ref:** `origin/main` @ `144d19e` (merged MAS revival `487abdb`, including `4df3722` *remove signpost Library sidebar item before MAS submission* and `80b00b3` *add LSApplicationCategoryType*)
- **App Metadata (`CosmoWhisper-Mac/CosmoWhisper.xcodeproj/project.pbxproj`):**
  - Bundle ID: `com.cosmowhisper.CosmoWhisper`
  - Marketing Version: `2.2.19` (`CURRENT_PROJECT_VERSION = 2`)
  - Deployment Target: `macOS 13.7+`
  - Category: `public.app-category.productivity`
  - Sandbox: `ENABLE_APP_SANDBOX = YES` (`CosmoWhisper.entitlements`: microphone, audio-input, user-selected read-write, network client)
  - StoreKit 2 Product ID: `com.cosmowhisper.personal.monthly` (`StoreManager.swift`)
- **Repos Audited (Read-Only):** `CosmoWhisper-Native`, `CosmoWhisper-App`, `CosmoWhisper-Downloads`, `Advertising`, `SocialMedia`

---

## 1. Executive Verdict

**Result: 0 PASS / 0 usable Mac App Store screenshots exist locally.**

No Mac App Store screenshots exist in `CosmoWhisper-Native` (including git history across all refs), `CosmoWhisper-Downloads`, `Advertising`, or `SocialMedia`. Eight candidate image files exist in `CosmoWhisper-App`, and **all 8 FAIL** Apple Mac App Store requirements (wrong aspect ratios, alpha channels present, AI-generated conceptual mockups with non-existent UI, legacy "The Aethel Manual" branding, or unrelated Netlify/Azure browser screenshots).

In addition, auditing the live SwiftUI code on `origin/main` surfaced **6 Mac App Store compliance & staleness issues** that directly affect what can be shown in screenshots (and what App Review will flag). **Fix the P0 code items before capturing final store screenshots** so every shot complies with Apple Review Guidelines **2.3.3** (accurate in-app screenshots) and **3.1.2(c)** (subscription disclosures).

> **Git Sync Note:** Local `main` in `CosmoWhisper-Native` (`db7e449`) is 27 commits behind `origin/main` (`144d19e`). Fast-forward `main` before building or merging so local builds match the MAS revival branch (`origin/feature/mas-revival` `b888522` is already merged into `origin/main`; `origin/mac-native-release` `c36a420` is an older parallel branch with `v2.1.2-mac`, `LocalSpeechService.swift`, and legacy web-shop billing).

---

## 2. Existing Local Asset Audit Table

All non-icon image assets found across all 5 repositories were inspected visually and checked for Apple's required 16:10 pixel dimensions (`2880x1800`, `2560x1600`, `1440x900`, `1280x800`) and flattened RGB (no alpha channel).

| # | Repository & Relative Path | Dimensions (px) | Aspect Ratio | Format / Alpha | Visual Contents | Score | Failure Reasons |
|---|---|---|---|---|---|---|---|
| 1 | `CosmoWhisper-App/website/public/mockup.png` | `626 × 641` | `0.98:1` | `32bpp ARGB` (**Alpha: Yes**) | AI-generated dark mockup showing fake sidebar (`Smart Commands`, `Settings`, `Language`, `Profile`) + neon waveform | **FAIL** | Not 16:10; below `1280x800`; has alpha channel; fake UI does not match SwiftUI MAS app (Guideline 2.3.3) |
| 2 | `CosmoWhisper-App/cosmo whisper.png` | `1024 × 1024` | `1:1` | `24bpp RGB` (No alpha) | Square promotional logo graphic (mic + wave + curved keyboard) | **FAIL** | Square artwork, not an app screenshot; wrong dimensions |
| 3 | `CosmoWhisper-App/marketing-site/assets/hero-bg.png` | `1024 × 1024` | `1:1` | `24bpp RGB` (No alpha) | Abstract hero background texture only | **FAIL** | Not an app screenshot; wrong dimensions |
| 4 | `CosmoWhisper-App/assets/manual/cosmo_hero_doc_v1_1769020375763.png` | `1024 × 1024` | `1:1` | `24bpp RGB` (No alpha) | 3D ear/waveform logo captioned **"THE AETHEL MANUAL"** | **FAIL / STALE** | Wrong/legacy brand name; square artwork; not app UI |
| 5 | `CosmoWhisper-App/assets/manual/ai_brain_narration_1769020411175.png` | `1024 × 1024` | `1:1` | `24bpp RGB` (No alpha) | Conceptual graphic captioned **"AI NARRATION"** | **FAIL** | Conceptual graphic, not app UI; wrong dimensions |
| 6 | `CosmoWhisper-App/assets/manual/smart_commands_infographic_1769020394489.png` | `1024 × 1024` | `1:1` | `24bpp RGB` (No alpha) | Conceptual graphic captioned **"VOICE COMMAND ECOSYSTEM"** (includes cloud server icon) | **FAIL** | Conceptual graphic, not app UI; implies cloud server; wrong dimensions |
| 7 | `CosmoWhisper-App/assets/manual/uploaded_image_1769009480862.png` | `1024 × 822` | `1.25:1` | `32bpp ARGB` (**Alpha: Yes**) | Chrome screenshot of Netlify dashboard (`app.netlify.com/projects/cosmowhisper/overview`) with personal bookmarks bar | **FAIL** | Not app UI; exposes personal bookmarks & internal deploy UI; wrong ratio & alpha |
| 8 | `CosmoWhisper-App/assets/manual/uploaded_image_1769011628556.png` | `1024 × 573` | `1.79:1` | `32bpp ARGB` (**Alpha: Yes**) | Microsoft Azure portal "Welcome to Azure!" screenshot | **FAIL** | Unrelated third-party web portal; wrong ratio & alpha |
| — | `CosmoWhisper-Native` (all refs) | — | — | — | Only `AppIcon.appiconset` (`1024x1024` 24bpp RGB, clean) + Windows logos | **NONE** | Zero Mac App Store screenshots committed |
| — | `CosmoWhisper-Downloads`, `Advertising`, `SocialMedia` | — | — | — | Zero screenshot images found | **NONE** | No Mac marketing/store assets present |

---

## 3. Current SwiftUI UI & MAS Compliance Audit (`origin/main`)

### 3.1 Verified Navigation & View Inventory

- **Main Window (`CosmoWhisperApp.swift`):** `WindowGroup("CosmoWhisper")`, `minWidth: 1000, minHeight: 700`, `.preferredColorScheme(.dark)`, `NSApp.setActivationPolicy(.regular)`.
- **Sidebar (`DashboardView.swift`):**
  - **Confirmed `Library` removed** in commit `4df3722` (removed from `EXPLORE` section and `switch selectedTab`; `LibraryView.swift` remains unreferenced in the directory).
  - `History` is commented out in the sidebar (`DashboardView.swift:27`).
  - **8 Active Sidebar Tabs:**
    - `EXPLORE`: **Overview** (`OverviewView`), **Spells** (`CommandsView`), **Premium** (`PaywallView`), **Subscription** (`AccountView`)
    - `AI LAB`: **Intelligence** (`IntelligenceView`), **Vocabulary** (`VocabularyView`), **Narration** (`NarrationView`)
    - `PREFERENCES`: **Settings** (`SettingsView`)
  - Footer: Active app context badge (`ContextManager`), 3 themes (`Cosmos`, `Emerald`, `Monochrome`), `Collapse Sidebar`.
- **Floating Recording HUD (`ContentView.swift` + `WindowManager.swift`):** `220×70` frosted dark capsule with starfield, animated mic orb, 12-bar `VoiceVisualizerView`, and gear button.
- **Menu Bar (`CosmoWhisperApp.swift`):** Mic icon with `Transcriptions: N`, `AI Model` submenu (`Llama 3.3 70B`, `Llama 3.1 8B`, `Mixtral 8x7B`), `Open Dashboard`, `Show Widget`, `Quit CosmoWhisper`.

### 3.2 Compliance & Staleness Findings (Fix Before Final Capture / Submission)

| Severity | File & Location | Issue | MAS / Screenshot Impact |
|---|---|---|---|
| **P0 — Blocker** | `Views/PaywallView.swift`, `Views/AccountView.swift`, `CosmoWhisper-App/website/src/App.tsx` | **Missing Privacy Policy & Support links in-app and missing website routes.** `PaywallView` links only to Apple's Standard EULA and `apps.apple.com/account/subscriptions`. No link to `https://cosmowhisper.com/privacy-mac` or `https://cosmowhisper.com/support` exists anywhere in `CosmoWhisper-Mac/CosmoWhisper/`. Furthermore, `CosmoWhisper-App/website/src/App.tsx` defines `/privacy`, `/terms`, `/contact`, `/faq` — **no `/privacy-mac` or `/support` routes**. | Violates **Guideline 3.1.2(c)** (auto-renewing subscription screen must include a working Privacy Policy link). Verify both live URLs return HTTP 200 and add them to `PaywallView.swift` & `AccountView.swift` before taking the Premium screenshot. |
| **P0 — Blocker** | `Views/IntelligenceView.swift` (lines 40–106), `Services/AIService.swift` (lines 11–47), `Managers/AudioRecorder.swift` (lines 270–280) | **Groq cloud dependency + hardcoded "Enterprise Unlock Code" + local-only claim mismatch.** `IntelligenceView` displays `"Groq (Free & Fast)"`, locks the `"Groq API Key"` field behind a hardcoded 5-digit unlock code with `"Need a code? Contact enterprise support"` / `"Custom API Keys are restricted to Enterprise Tier"`. Meanwhile, `PaywallView.swift:11` claims *"Local dictation stays free"*, yet `origin/main` has **no local speech engine** (`AudioRecorder.swift` calls `AIService.shared.transcribe` -> `https://api.groq.com/openai/v1/audio/transcriptions` with an empty Bearer token unless unlocked; `LocalSpeechService.swift` only exists on older `origin/mac-native-release`). | High rejection risk under **Guideline 3.1.1** (out-of-app Enterprise unlock code bypassing IAP), **Guideline 2.1** (dictation fails with HTTP 401 out-of-the-box without a key), and **Guideline 2.3.1** (hidden feature / inaccurate local dictation claim). **Do NOT screenshot `IntelligenceView` in its current state.** |
| **P1 — High** | `Views/CommandsView.swift:22` | **Windows PowerShell copy leaked into macOS app.** The `"System Access"` spell card states: *"Converts voice to PowerShell commands. Try: 'System Control list all files in this directory.'"* | Violates **Guideline 2.3 / 2.4.5** (cross-platform Windows reference + implies sandbox-disallowed shell execution). Remove or replace with macOS-safe copy; keep scrolled out of view if capturing before fix. |
| **P1 — High** | `Views/WelcomeView.swift:19`, `Views/LanguageView.swift:31` | **Stale third-party `"Groq"` references** in onboarding slide 1 (*"using Groq-powered AI"*) and `LanguageView` (*"Groq will prioritize British spelling"*). | Conflicts with privacy/local-first MAS positioning; avoid capturing `WelcomeView` slide 1 until copy matches actual MAS architecture. |
| **P1 — High** | `Views/OverviewView.swift:241-265`, `Views/SettingsView.swift:197-201` | **Sandbox-incompatible `tccutil` / `killall System Events` permission reset buttons.** `deepResetPermissions()` spawns `/usr/bin/tccutil` and `/usr/bin/killall`, which fail in App Sandbox (`ENABLE_APP_SANDBOX = YES`) and risk **Guideline 2.4.5** rejection. | Ensure Accessibility & Automation are granted during capture so neither the red warning banner nor `"Self-Repair System Permissions"` appears in screenshots, and remove `tccutil`/`killall` calls for MAS. |
| **P2 — Medium** | `Views/VocabularyView.swift:83` | **Personal name & vendor in placeholder text:** `"e.g. Louis de Souza, Groq API, specialized jargon, family names..."`. | Populate clean demo vocabulary hints before capturing Shot #4 so the placeholder is hidden, and scrub the hardcoded placeholder in code. |
| **P2 — Medium** | `Views/DashboardView.swift:165` | **Sidebar header always displays `"PRO EDITION"`** regardless of `store.isPremium` state. | Potentially misleading on Free tier (Guideline 2.3.3); bind badge to `store.isPremium` (`"PRO"` vs `"MAC EDITION"`). |
| **P2 — Medium** | `Views/NarrationView.swift:28` | Minor brand typo in default Playground text: `"Cosmo Whisperer assistant"` instead of `"CosmoWhisper assistant"`. | Replace with clean demo text when capturing Shot #5 (and fix string in code). |

---

## 4. Apple Mac App Store Screenshot Technical Requirements

| Requirement | Specification |
|---|---|
| **Accepted 16:10 Pixel Sizes** | **`2880 × 1800` px (recommended Retina master)**, `2560 × 1600` px, `1440 × 900` px, or `1280 × 800` px |
| **Aspect Ratio** | Exact **16:10** (`1.6000`) |
| **File Format & Color** | **PNG (preferred)** or JPEG; **sRGB or Display P3**, **24-bit RGB with NO alpha channel** (App Store Connect rejects RGBA PNGs!) |
| **Count** | Minimum 1, maximum 10 — **recommended: 6 shots** (first 3 appear prominently in Mac App Store search results & header) |
| **Content Rules** | Must show the actual running macOS MAS binary (Guideline 2.3.3); no Windows chrome/PowerShell references; no fake sidebar tabs (`Library`, `Profile`); no personal usernames/bookmarks; no red error/permission banners; no hardcoded prices contradicting StoreKit localized `displayPrice`. |

---

## 5. Fresh 6-Shot Mac App Store Screenshot Plan (`2880 × 1800` Retina 16:10)

Design approach: Capture the **actual native SwiftUI window** on a clean macOS 15 Retina display (dark wallpaper / deep cosmic backdrop, `Cosmos` theme default, sidebar expanded at `250 pt`, clean macOS menu bar with CosmoWhisper mic icon visible, zero personal notifications/icons), then optionally place each crisp app capture inside a subtle `2880 × 1800` marketing frame with a clean 1-line headline + short subtitle at top (leaving ≥82% of canvas for authentic macOS UI, high readability at thumbnail size).

| Shot | Filename | App Screen & Exact State | Demo Data to Seed | Marketing Caption (Headline / Subtitle) | Must Avoid |
|---|---|---|---|---|---|
| **01 (Hero)** | `01_overview_dictation.png` | **Overview** (`OverviewView`) + floating **Recording HUD** (`ContentView`) positioned cleanly near bottom-right in active **Listening** state (animated blue/purple waveform, no error badge). `AX` & `AUTO` trusted (green checkmarks). `showHints = true` collapsed or neatly scrolled below fold. | `transcriptionCount = 142` (`7.1h` reclaimed); `Dictation Test` box populated with: *"Quarterly product roadmap review: ship native macOS dictation updates, streamline voice workflows, and keep every draft effortless."* | **Speak Naturally. Type Effortlessly.** / *Instant voice-to-text across macOS — no account or sign-in required.* | Red `"Permissions"` HUD border; orange `"macOS is blocking global hotkeys"` warning; `"0"` stats. |
| **02** | `02_magic_spells.png` | **Spells** (`CommandsView`) scrolled to top showing the 3 `HeroCard`s (*Read it to me*, *Change the Vibe*, *Polyglot Mode*) + top 2 rows of `CommandCard`s (*The Reader*, *Tone Shift: Pro*, *Tone Shift: Chill*, *The Rewriter*, *Translator*, *Task Master*). | Default cards (top grid only — do NOT scroll down to `"System Access"` PowerShell card unless removed first). | **Voice Commands That Edit for You** / *Rewrite, translate, summarize, and extract action items in one phrase.* | `"System Access"` (PowerShell) card; `"The Nuke"` card; clipped bottom row. |
| **03** | `03_vocabulary_corrections.png` | **Vocabulary** (`VocabularyView`) with both **Transcription Hints** and **Instant Corrections** populated cleanly, `SECURE MODE` visible. | Hints: `CosmoWhisper, SwiftUI, StoreKit, macOS, Q4 Roadmap, Kubernetes, Anthropic` <br> Rules: `my email` → `hello@cosmowhisper.com`, `meeting link` → `https://meet.example.com/standup`, `sign off` → `Best regards,\nAlex Morgan` | **Custom Vocabulary & Instant Snippets** / *Teach CosmoWhisper your terminology, names, and multi-line text expansions.* | Default placeholder containing `"Louis de Souza, Groq API"`; empty rules state. |
| **04** | `04_settings_shortcuts.png` | **Settings** (`SettingsView`) showing **AX TRUSTED** + **AUTO TRUSTED** green badges, **Push-To-Talk Shortcut** (`Right Option (Default)` + Mouse Shortcut), **Audio & Microphone** (live Sound Check bar mid-level, Sensitivity slider at `65%`, Action Sounds ON), and **Insertion Method** (`Fast Paste` selected, `Restore Clipboard Content` ON). | Both permissions granted so the red `Permission Required` card is absent. | **Built for Your Mac Workflow** / *Hold Right Option or a mouse button to dictate, with clipboard restore and live mic tuning.* | Pulsing red `AX REQUIRED` / `AUTO REQUIRED` badges; `Hard Reset Permissions` button. |
| **05** | `05_narration_and_themes.png` | **Narration** (`NarrationView`) showing **Voice Design** (enhanced macOS voice selected, Rate `0.50`, Pitch `1.00`) and **Playground** with clean sample text — optionally shown with the **Emerald** theme selected (or `Cosmos` for strict visual uniformity) to highlight the 3 built-in themes in the sidebar footer. | `testText`: *"Welcome to CosmoWhisper for Mac. Highlight any paragraph and say 'Read This' to listen hands-free with natural system voices."* | **Hands-Free Voice Narration** / *Listen back to emails, articles, and drafts with customizable macOS voices.* | Default `"Cosmo Whisperer"` typo. |
| **06** | `06_premium_privacy.png` | **Premium** (`PaywallView`) — **capture ONLY after P0 fix** adds Privacy Policy (`cosmowhisper.com/privacy-mac`) and Support (`cosmowhisper.com/support`) links and aligns copy with actual billing/transcription architecture. Show live StoreKit localized price (`Subscribe — $X.XX/month`), `Restore Purchases`, `Manage Subscription`, and auto-renewal terms. | StoreKit sandbox/local `.storekit` configuration loaded so button displays real formatted price (not bare `"Subscribe"` fallback). | **No Account. Apple-Managed Subscription.** / *Start dictating right away. Upgrade anytime with StoreKit and Apple ID privacy.* | Bare `"Subscribe"` button missing price; missing Privacy Policy link; any mention of PayPal/Stripe/Groq/Enterprise code. |

> **Why `IntelligenceView` is excluded from the 6 shots:** Until `IntelligenceView.swift` removes the `"Groq (Free & Fast)"` label and the `"Enterprise Unlock Code"` gate (P0 compliance blocker), it must **not** appear in Mac App Store screenshots. Once replaced with a clean MAS-compliant AI Mode / Personality selector (`All Raw`, `Straight Talk`, `The Sweet Spot`, `Storyteller`), it can replace Shot #5 or become Shot #7.

---

## 6. Reproducible Capture & Verification Playbook (macOS)

### 6.1 Option A — Direct Retina Capture on a Mac (`2880 × 1800` exact)

1. **Prep a clean macOS desktop:**
   - Set display scaled resolution to **1440 × 900 HiDPI** (native `2880 × 1800` backing pixels on Retina MacBook Pro / virtual HiDPI display).
   - Hide desktop icons and clean the menu bar:
     ```bash
     defaults write com.apple.finder CreateDesktop false && killall Finder
     ```
   - Grant **Accessibility** and **Automation** to CosmoWhisper in *System Settings → Privacy & Security* so badges show green (`AX TRUSTED`, `AUTO TRUSTED`).
2. **Seed clean demo `UserDefaults` for the sandboxed container:**
   ```bash
   CONTAINER="$HOME/Library/Containers/com.cosmowhisper.CosmoWhisper/Data/Library/Preferences/com.cosmowhisper.CosmoWhisper.plist"
   defaults write "$CONTAINER" hasCompletedOnboarding -bool true
   defaults write "$CONTAINER" final_release_v1 -bool true
   defaults write "$CONTAINER" transcriptionCount -int 142
   defaults write "$CONTAINER" showHints -bool false
   defaults write "$CONTAINER" selectedTheme -string "Cosmos"
   defaults write "$CONTAINER" customVocabulary -string "CosmoWhisper, SwiftUI, StoreKit, macOS, Q4 Roadmap, Kubernetes"
   defaults write "$CONTAINER" micSensitivity -float 0.65
   defaults write "$CONTAINER" restoreClipboard -bool true
   ```
3. **Launch CosmoWhisper** and position the window centered at `1200 × 760` pt (`2400 × 1520` px at 2×) so it sits cleanly inside the `2880 × 1800` Retina frame.
4. **Capture full Retina display per tab (no cursor, no shadow artifacts):**
   ```bash
   mkdir -p ~/Desktop/mas-screenshots/raw ~/Desktop/mas-screenshots/final

   # Run after navigating to each tab in the 6-shot list:
   screencapture -x -t png ~/Desktop/mas-screenshots/raw/01_overview_dictation.png
   screencapture -x -t png ~/Desktop/mas-screenshots/raw/02_magic_spells.png
   screencapture -x -t png ~/Desktop/mas-screenshots/raw/03_vocabulary_corrections.png
   screencapture -x -t png ~/Desktop/mas-screenshots/raw/04_settings_shortcuts.png
   screencapture -x -t png ~/Desktop/mas-screenshots/raw/05_narration_and_themes.png
   screencapture -x -t png ~/Desktop/mas-screenshots/raw/06_premium_privacy.png
   ```
5. **Normalize to exact `2880 × 1800`, sRGB, 24-bit RGB (strip alpha channel!) and validate:**
   ```bash
   python3 - <<'PY'
   import glob, os
   from PIL import Image

   os.makedirs(os.path.expanduser("~/Desktop/mas-screenshots/final"), exist_ok=True)
   for path in sorted(glob.glob(os.path.expanduser("~/Desktop/mas-screenshots/raw/*.png"))):
       im = Image.open(path)
       # Flatten alpha onto deep cosmic dark navy (#0D1426) -> 24-bit RGB (no alpha)
       if im.mode in ("RGBA", "LA") or "transparency" in im.info:
           bg = Image.new("RGB", im.size, (13, 20, 38))
           bg.paste(im.convert("RGBA"), mask=im.convert("RGBA").split()[3])
           im = bg
       else:
           im = im.convert("RGB")
       # Exact 16:10 Retina target
       if im.size != (2880, 1800):
           im = im.resize((2880, 1800), Image.Resampling.LANCZOS)
       out = os.path.join(os.path.expanduser("~/Desktop/mas-screenshots/final"), os.path.basename(path))
       im.save(out, format="PNG", optimize=True)
       # Verify
       check = Image.open(out)
       assert check.size == (2880, 1800), f"Bad size: {check.size}"
       assert check.mode == "RGB", f"Alpha still present: {check.mode}"
       print(f"PASS  {os.path.basename(out)}  {check.size[0]}x{check.size[1]}  mode={check.mode}")
   PY
   ```
   *(Restore desktop icons afterward with `defaults write com.apple.finder CreateDesktop true && killall Finder`.)*

### 6.2 Option B — Automated XCUITest + GitHub Actions (`macos-15`) Pipeline

Because `CosmoWhisper-Native` already builds unsigned on `macos-15` (`.github/workflows/appstore-macos.yml`), screenshot capture can be automated on every release:

1. **Add a lightweight launch-argument demo hook** (wrapped in `#if DEBUG || SCREENSHOT_MODE`) inside `DashboardView.swift` that reads `--screenshot-tab=<tab>` and `--demo-seed` to pre-populate the clean demo text/stats from Section 5 without touching production `UserDefaults`.
2. **Add a macOS UI Testing Target (`CosmoWhisperUITests`)** in `CosmoWhisper.xcodeproj` that launches `XCUIApplication()` for each of the 6 tabs at window size `1440 × 900` pt (or `2880 × 1800` px HiDPI), waits 1.5s for SwiftUI animations to settle, and captures `XCUIScreen.main.screenshot().pngRepresentation` as `XCTAttachment`s (or writes PNGs directly to `$RUNNER_TEMP/screenshots/`).
3. **Run in GitHub Actions (`workflow_dispatch` on `macos-15`):**
   ```yaml
   - name: Capture macOS App Store Screenshots
     run: |
       xcodebuild test \
         -project CosmoWhisper-Mac/CosmoWhisper.xcodeproj \
         -scheme CosmoWhisper \
         -destination 'platform=macOS' \
         -only-testing:CosmoWhisperUITests/ScreenshotCaptureTests \
         CODE_SIGNING_ALLOWED=NO
   - name: Flatten RGB & Verify 2880x1800
     run: python3 scripts/verify_mas_screenshots.py "$RUNNER_TEMP/screenshots"
   - name: Upload Screenshot Artifact
     uses: actions/upload-artifact@v4
     with:
       name: mas-screenshots-2880x1800
       path: ${{ runner.temp }}/screenshots/final/*.png
   ```

---

## 7. Pre-Submission Checklist (`2.2.20` Build `3` — `fix/mas-update-2.2.20`)

- [x] Verify `https://cosmowhisper.com/privacy-mac` (HTTP 200, 9,568 bytes, literal email) and `https://cosmowhisper.com/support` (HTTP 200, 8,600 bytes, literal email).
- [x] Add Privacy Policy, Support, and Apple Standard EULA links to `PaywallView.swift`, `AccountView.swift`, and `SettingsView.swift` (Guideline 3.1.2(c)).
- [x] Resolve `IntelligenceView.swift` + `AIService.swift` + `AudioRecorder.swift` P0 issues (removed Groq/Enterprise Unlock UI; wired on-device Apple `Speech` / `SFSpeechRecognizer` as the default local dictation engine when no cloud key is configured, plus `INFOPLIST_KEY_NSSpeechRecognitionUsageDescription`).
- [x] Add `PrivacyInfo.xcprivacy` (`NSPrivacyTracking = false`, `NSPrivacyAccessedAPICategoryUserDefaults` reason `CA92.1`) and wire into `CosmoWhisper.xcodeproj/project.pbxproj` Resources build phase.
- [x] Set `INFOPLIST_KEY_ITSAppUsesNonExemptEncryption = NO` in Debug & Release in `project.pbxproj` (standard Apple OS `CryptoKit` / `URLSession` TLS only; see Section 8.2).
- [x] Scrub stale copy: `CommandsView.swift` (PowerShell), `WelcomeView.swift` (Groq), `VocabularyView.swift` (personal name/vendor), `NarrationView.swift` (`Cosmo Whisperer`), `DashboardView.swift` (dynamic `PRO EDITION` / `FREE EDITION`), and removed sandbox-incompatible `tccutil`/`killall` calls in `OverviewView.swift` & `SettingsView.swift`.
- [x] Add automated compliance check + unsigned Release/Debug build + `2880 × 1800` RGB screenshot workflow (`.github/workflows/macos-build-and-screenshots.yml` + `scripts/verify_mas_screenshots.py`).
- [ ] Run `.github/workflows/macos-build-and-screenshots.yml` on GitHub Actions (`macos-15`) for branch `fix/mas-update-2.2.20` and visually inspect all 6 downloaded PNGs from artifact `mas-screenshots-2.2.20`.
- [ ] Verify EU DSA Trader Status and Age Rating questionnaire in App Store Connect.
- [ ] Only after `2.2.19 (2)` review finishes and Louis approves: merge `fix/mas-update-2.2.20` → `main` and trigger `appstore-macos.yml`.

---

## 8. 18-Domain Pre-Submission Store Audit Summary (`2.2.20` Build `3`)

**Date Audited:** `2026-12-29` | **Branch:** `fix/mas-update-2.2.20` | **Live `origin/main` Protected:** `144d19e` (`2.2.19` build `2`, untouched)

### 8.1 Verdict: **READY FOR CI BUILD & SCREENSHOT VERIFICATION** *(0 Code P0 Failures; 2 Pending Operational Checks Before Submit)*
- **Code / Repo P0s:** All resolved on `fix/mas-update-2.2.20`
- **Operational Gates Before Submission:** (1) Run `macos-build-and-screenshots.yml` on `macos-15` to verify Release/Debug `xcodebuild` + inspect the 6 fresh `2880×1800` PNGs; (2) Confirm App Store Connect EU DSA Trader Status & StoreKit Sandbox E2E test on a Mac.

| ID | Severity | Domain | Status | Evidence (`fix/mas-update-2.2.20`) |
| :--- | :--- | :--- | :--- | :--- |
| 01 | P0 | Privacy & Support URLs | **PASS** | Live verified HTTP 200 & literal email (no Cloudflare obfuscation): `https://cosmowhisper.com/privacy-mac` (9,568 B) & `https://cosmowhisper.com/support` (8,600 B). Linked in `PaywallView.swift`, `AccountView.swift`, and `SettingsView.swift`. |
| 02 | P0/P1/P2 | Copy Hygiene | **PASS** | Removed `PowerShell`, `Groq`, `Llama`/`Mixtral` menu items, hardcoded unlock code, `"Louis de Souza"`, `"Cosmo Whisperer"`, and hardcoded `"PRO EDITION"` (now bound to `store.isPremium`). |
| 03 | P0 | AI Disclosure, Consent & Safety | **PASS** | `IntelligenceView.swift` shows `"CosmoWhisper Private macOS Engine"` (no account, no API keys, no unlock PIN). `AIService.swift` defaults to 100% on-device `SFSpeechRecognizer` + local text polish with zero unauthenticated network calls when no cloud key exists. |
| 04 | P0 | Account Deletion, Login & Demo | **PASS** | No account creation or login exists (`LoginView.swift` & `LicenseManager.swift` removed in MAS revival). Core dictation & `Dictation Test` box work immediately on first launch with zero sign-in walls. |
| 05 | P0 | Crashes, Stability & Performance | **PENDING CI** | Static Swift syntax/delimiter checks pass across all 40 Swift files; local `SFSpeechRecognizer` includes thread-safe `NSLock` continuation guard and 15s timeout cancellation. Verify clean Release & Debug build via `macos-build-and-screenshots.yml` + manual smoke test on macOS. |
| 06 | P1 | Accessibility | **WARN (P1)** | Standard SwiftUI controls/links/toggles carry labels; icon-only buttons (`ContentView` orb/gear, `DashboardView` theme dots, `VocabularyView` trash/delete) can be further enhanced with explicit `.accessibilityLabel`s before declaring VoiceOver Accessibility Nutrition Labels. |
| 07 | P0/P1 | Health & Wellness Claims | **N/A** | Productivity voice dictation utility; no health, medical, or wellness claims. |
| 08 | P0/P1 | Permissions, `PrivacyInfo` & Sandbox | **PASS** | `ENABLE_APP_SANDBOX = YES`, `ENABLE_HARDENED_RUNTIME = YES`, `LSApplicationCategoryType = "public.app-category.productivity"`, `PrivacyInfo.xcprivacy` wired in `PBXResourcesBuildPhase` (`NSPrivacyTracking = false`, `UserDefaults` `CA92.1`), `NSMicrophoneUsageDescription`, `NSSpeechRecognitionUsageDescription`, `NSAppleEventsUsageDescription` all set in Debug & Release; zero `tccutil`/`killall` calls. |
| 09 | P0 | Signing, Packaging & CI | **PASS** | `appstore-macos.yml` archives unsigned (`CODE_SIGNING_ALLOWED=NO`) on `macos-15`, ad-hoc signs with entitlements, and signs at export via ASC API key. Version strictly bumped to `2.2.20` (`CURRENT_PROJECT_VERSION = 3`). `origin/main` (`144d19e`) untouched. |
| 10 | P1 | Fresh Screenshots & Store Media | **READY FOR CI** | `#if DEBUG` `--render-screenshots` runner in `CosmoWhisperApp.swift` + `scripts/verify_mas_screenshots.py` + `macos-build-and-screenshots.yml` generate and validate all 6 shots at exact `2880×1800` 24-bit RGB (no alpha). Run workflow & inspect artifacts before ASC upload. |
| 11 | P0/P1 | Metadata & Minimum Functionality | **PASS** | Sidebar (`Overview`, `Spells`, `Premium`, `Subscription`, `Intelligence`, `Vocabulary`, `Narration`, `Settings`) has zero removed/stub tabs (`Library` removed in `4df3722`). Native `WindowGroup` + menu bar + floating HUD + StoreKit 2 + local Speech Recognition. |
| 12 | P0 | Payments, Subscriptions & Restore | **PASS** | StoreKit 2 only (`StoreManager.swift`, `com.cosmowhisper.personal.monthly`), localized `product.displayPrice` in Release, `Transaction.updates` listener + revocation sync (`revocationDate == nil`), `Restore Purchases`, `Manage Subscription`, auto-renewal disclosure, Privacy Policy, Support, and Apple Standard EULA links. Zero Stripe/PayPal/external payment links. |
| 13 | P1 | Age Ratings & Age Assurance | **MANUAL ASC** | Confirm `4+` age rating questionnaire in App Store Connect (no UGC, no adult/violent content, no unfettered browser inside app). |
| 14 | P0/P1 | Countries & EU DSA Compliance | **MANUAL ASC** | Verify EU Digital Services Act (DSA) Trader / Non-Trader status is completed in App Store Connect before shipping to EU storefronts. |
| 15 | P0/P1 | Export Compliance & Encryption | **PASS (NOTE)** | `INFOPLIST_KEY_ITSAppUsesNonExemptEncryption = NO` set in Debug & Release (`project.pbxproj`). Uses only standard Apple OS encryption (`CryptoKit` AES-GCM for optional local `.cvault` settings backup + `URLSession` HTTPS/TLS). See Section 8.2. |
| 16 | P1 | Reviewer Notes | **PASS** | Draft reviewer notes included in Section 8.4 below (no-account flow, on-device speech recognition, Dictation Test box without Accessibility, StoreKit Sandbox restore). |
| 17 | P0 | E2E Testing (Free/Paid/Fallback) | **PENDING MAC** | Local dictation path (`SFSpeechRecognizer` + mic/speech denied error handling) and StoreKit 2 restore/revocation wired cleanly in code; run quick Free + StoreKit Sandbox E2E check on macOS before submitting `2.2.20`. |
| 18 | P0 | Secrets & Hidden Features Scan | **PASS** | Zero hardcoded API keys, tokens, passwords, or unlock codes (`10810` removed) in `CosmoWhisper-Mac/CosmoWhisper/`. Redacted secret scan passed with 0 hits in app source. *(Note: legacy `.github/workflows/appstore-submit.yml` from older branch history is not triggered and should remain unused in favor of `appstore-macos.yml`.)* |

### 8.2 Export Compliance Rationale (`ITSAppUsesNonExemptEncryption`)
- **Setting:** `INFOPLIST_KEY_ITSAppUsesNonExemptEncryption = NO` in both `Debug` and `Release` target build configurations (`CosmoWhisper-Mac/CosmoWhisper.xcodeproj/project.pbxproj`).
- **Basis:** CosmoWhisper bundles **zero** custom or third-party cryptographic libraries. All cryptography uses built-in macOS system frameworks only:
  1. Standard HTTPS/TLS via `URLSession` / `StoreKit`.
  2. Apple `CryptoKit` (`AES.GCM` + `SHA256`) in `VaultManager.swift` strictly for user-initiated local settings backup/restore (`.cvault` file).
- **App Store Connect Verification:** Because `ITSAppUsesNonExemptEncryption` is explicitly declared in the generated `Info.plist`, App Store Connect clears the "Missing Compliance" warning automatically on upload. If an App Store Connect export compliance prompt still appears for a future build, confirm **"Uses standard encryption provided by Apple's operating system only"** (no custom/proprietary crypto; no CCATS required).

### 8.3 Local Dictation Integration (`AIService.swift` + `AudioRecorder.swift`)
- When no cloud API key is stored in Keychain (100% of Mac App Store installs), `AIService` now:
  - Skips any unauthenticated startup network request in `warmUp()`.
  - Routes `transcribe(fileURL:)` directly to Apple's on-device `SFSpeechRecognizer` (`SFSpeechURLRecognitionRequest`, `taskHint = .dictation`, `requiresOnDeviceRecognition = true` when supported, `addsPunctuation = true` on macOS 13+, `contextualStrings` seeded from the user's `VocabularyView` hints, `NSLock`-protected continuation with 15-second timeout cancellation).
  - Performs local text cleanup in `process(text:)` (`literal`, `concise`, `balanced`, `detailed`) with zero external network calls.
  - Declares `INFOPLIST_KEY_NSSpeechRecognitionUsageDescription` in both Debug and Release builds.

### 8.4 App Store Connect Reviewer Notes (Copy-Paste for `2.2.20`)
> **No account or sign-in required.**
> 1. Launch CosmoWhisper — the main dashboard opens directly with a built-in **Dictation Test** text box on the **Overview** screen.
> 2. Grant **Microphone** and **Speech Recognition** permissions when prompted to dictate locally on-device (no API key or external account needed).
> 3. **Accessibility** and **Automation** permissions are optional: they enable global push-to-talk (Right Option) and auto-pasting into other apps. Without them, dictation works inside the Overview **Dictation Test** box with the **Copy Test Text** button.
> 4. **StoreKit 2 Subscription (`com.cosmowhisper.personal.monthly`):** Open the **Premium** or **Subscription** tab in the sidebar to test Sandbox purchase, **Restore Purchases**, and **Manage Subscription**, along with direct links to Privacy Policy (`https://cosmowhisper.com/privacy-mac`), Support (`https://cosmowhisper.com/support`), and Apple's Standard EULA.

### 8.5 GitHub Actions Verification Steps (No Submission Triggered)
1. Push branch `fix/mas-update-2.2.20` (automatically triggers `.github/workflows/macos-build-and-screenshots.yml`, or run manually via **Actions → macOS Build & MAS Screenshots (v2.2.20) → Run workflow** on branch `fix/mas-update-2.2.20`).
2. Confirm all steps pass green: **Static MAS compliance guardrail check**, **Build Release (unsigned)**, **Build Debug (unsigned)**, **Generate fresh 2880x1800 screenshots**, and **Upload verified screenshot artifact**.
3. Download artifact **`mas-screenshots-2.2.20`** and visually inspect all 6 PNGs (`01_overview_dictation.png` through `06_premium_privacy.png`).
4. Do **NOT** trigger `appstore-macos.yml` or merge to `main` until `2.2.19 (2)` review completes and Louis explicitly approves shipping `2.2.20 (3)`.
