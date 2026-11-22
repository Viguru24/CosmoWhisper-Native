<div align="center">

# 🎙️ CosmoWhisper Native

### High-Performance Native AI Voice Dictation & Real-Time Transcription
*100% Offline • Zero Cloud • Push-to-Talk Into Any App • Built with Swift (macOS) & .NET 8 / C++ (Windows)*

<br/>

[![Official Website](https://img.shields.io/badge/🌐%20Official%20Website-CosmoWhisper.com-8B5CF6?style=for-the-badge&logo=google-chrome&logoColor=white)](https://cosmowhisper.com)
[![Leave a Review](https://img.shields.io/badge/⭐%20Leave%20a%20Review-CosmoWhisper.com-FFC107?style=for-the-badge&logo=star&logoColor=black)](https://cosmowhisper.com/#reviews)
[![Download macOS DMG](https://img.shields.io/badge/📥%20Download-macOS_DMG_v2.1.2-000000?style=for-the-badge&logo=apple&logoColor=white)](https://github.com/Viguru24/CosmoWhisper-Native/releases/download/v2.1.2-mac/CosmoWhisper_v2.1.2_macOS.dmg)
[![Download Windows Setup](https://img.shields.io/badge/📥%20Download-Windows_Setup_v2.2.18-0078D6?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Viguru24/CosmoWhisper-Downloads/releases/download/v2.2.18/CosmoWhisper-Setup-2.2.18.exe)
[![Privacy First](https://img.shields.io/badge/Privacy-100%25%20On--Device-00ff88?style=for-the-badge&logo=shield)](https://github.com/Viguru24/CosmoWhisper-Native)
[![License](https://img.shields.io/badge/License-GPLv3-blue.svg?style=for-the-badge)](LICENSE)

<p align="center">
  <a href="#-quick-install">📥 <b>Quick Install</b></a> •
  <a href="#-key-features">✨ <b>Features</b></a> •
  <a href="#-leave-a-review--feedback">⭐ <b>Reviews & Feedback</b></a> •
  <a href="#-feature-comparison">📊 <b>Comparison</b></a> •
  <a href="#-architecture">🛠️ <b>Architecture</b></a> •
  <a href="#-ecosystem">🌟 <b>Ecosystem</b></a>
</p>

</div>

---

## ⭐ Leave a Review & Community Feedback

Have you been using CosmoWhisper for your daily workflow, coding, or writing? We'd love your feedback!
- 💬 **[Share your Review on CosmoWhisper.com](https://cosmowhisper.com/#reviews)**: Your ratings and feedback directly shape our roadmap and upcoming engine optimizations.
- 🌐 Visit **[CosmoWhisper.com](https://cosmowhisper.com)** for guides, smart command tutorials, and product updates.

---

## ✨ Key Features

- **🔒 100% On-Device Sovereignty:** Powered by local OpenAI Whisper models. No audio is ever recorded, transmitted, or uploaded to cloud servers.
- **⚡ Global Push-to-Talk Hotkey:** Hold your custom hotkey (e.g. `Fn`, `Right Alt`, or `Caps Lock`) to dictate anywhere — your code editor, Slack, Word, Discord, or browser.
- **🏎️ Native Performance & Low Overhead:** Written in pure **Swift / SwiftUI** on macOS (Metal GPU accelerated) and **.NET 8 / C++** on Windows (DirectML GPU accelerated). No heavy Electron framework.
- **🎯 Intelligent Punctuation & Formatting:** Auto-formats paragraphs, capitalizes proper nouns, and strips filler words (*"um"*, *"ah"*).
- **🌍 99+ Languages Supported:** Seamless multilingual speech recognition with automatic language detection.

---

## 📊 Feature Comparison

| Feature | Superwhisper ($10/mo) | Wispr Flow ($15/mo) | MacWhisper Pro ($35) | 🎙️ **CosmoWhisper** |
| :--- | :---: | :---: | :---: | :---: |
| **100% Free & Open Source** | ❌ | ❌ | ❌ | **✅ Free Forever** |
| **100% On-Device AI** | ✅ | ❌ (Cloud) | ✅ | **✅ Local AI** |
| **System-Wide Push-to-Talk** | ✅ | ✅ | ⚠️ (Manual) | **✅ Native Global Hook** |
| **Cross-Platform (macOS + Windows)** | ❌ (Mac only) | ❌ (Mac only) | ❌ (Mac only) | **✅ macOS & Windows** |
| **No Subscription Required** | ❌ | ❌ | ⚠️ | **✅ 100% Sovereign** |

---

## ⚡ Quick Install

### macOS (Apple Silicon M1/M2/M3/M4 & Intel)
1. **[📥 Download CosmoWhisper_v2.1.2_macOS.dmg](https://github.com/Viguru24/CosmoWhisper-Native/releases/download/v2.1.2-mac/CosmoWhisper_v2.1.2_macOS.dmg)**.
2. Drag `CosmoWhisper.app` to your **Applications** folder.
3. Grant **Microphone** and **Accessibility** permissions on first launch.

### Windows 10 & 11 (64-bit)
1. **[📥 Download CosmoWhisper-Setup-2.2.18.exe](https://github.com/Viguru24/CosmoWhisper-Downloads/releases/download/v2.2.18/CosmoWhisper-Setup-2.2.18.exe)**.
2. Run the installer and launch CosmoWhisper from your System Tray.
3. Or install via Microsoft Store: [Get CosmoWhisper on Microsoft Store](https://apps.microsoft.com/detail/9MTNN4KVNHLV).

---

## 🛠️ macOS Development Setup (Swift & Xcode)

```bash
# Clone the repository
git clone https://github.com/Viguru24/CosmoWhisper-Native.git
cd CosmoWhisper-Native
```

1. Open Xcode -> **Create New macOS SwiftUI App**.
2. Drag and drop all files from `/Sources` into your Xcode project navigator.
3. In **Signing & Capabilities**, add **App Sandbox** -> Enable **Microphone**.
4. Press `Cmd + R` to build and run!

---

## 🌟 The Ecosystem

Explore other high-performance sovereign software:
- 🎬 **[Vixz YouTube Player (Android)](https://github.com/Viguru24/YouTube)** — Ad-free YouTube player with AI summaries and fluid gestures.
- 🌌 **[Cosmo Symphony (Windows)](https://github.com/Viguru24/Video)** — GPU-accelerated video & photo studio built with Rust & Tauri v2.
- 🖥️ **[Vixz Desktop (Windows)](https://github.com/Viguru24/VixzDesktop)** — Modern glassmorphic desktop YouTube client.

---

<div align="center">
  <sub>Released under the GNU GPL v3.0 License • Built with ❤️ by <a href="https://github.com/Viguru24">Viguru24</a> • <a href="https://cosmowhisper.com">CosmoWhisper.com</a></sub>
</div>

---

<!-- VIGURU24-ECOSYSTEM-START -->
## 🌟 The Viguru24 Ecosystem

Explore the full suite of local-first applications by **[Viguru24](https://github.com/Viguru24)** ([Showcase Portal](https://viguru24.github.io)):
- 🌌 **[Cosmo Symphony](https://github.com/Viguru24/Video)** — GPU-accelerated video & photo orchestrator, AI 4K/8K upscaler & local Wi-Fi phone-to-PC sharing for Windows.
- 🎬 **[Vixz YouTube Player (Android)](https://github.com/Viguru24/YouTube)** — Ad-free YouTube player with SponsorBlock, AI summaries, offline downloads & fluid gestures.
- 🖥️ **[Vixz Desktop (Windows)](https://github.com/Viguru24/VixzDesktop)** — Glassmorphic desktop YouTube player & AI Copilot for Windows.
- 🛰️ **[Kin-Tracker](https://github.com/Viguru24/Kin-Tracker)** — Private, 24/7 real-time family safety radar & GPS transit network for Android.
- 📖 **[Cosmo Compendium](https://github.com/Viguru24/cosmo-compendium)** — Smart tactile journal for recipes, craft formulas, and maker notes with AI scanning & Cook Mode.
- 🗣️ **[FluencyAI](https://github.com/Viguru24/FluencyAI)** — AI-powered English language tutoring PWA with interactive roleplay & voice immersion.
- 🚀 **[MultiGravity Pro](https://github.com/Viguru24/multigravity-pro)** — Run multiple Antigravity IDE profiles simultaneously with isolated accounts & settings.
<!-- VIGURU24-ECOSYSTEM-END -->
