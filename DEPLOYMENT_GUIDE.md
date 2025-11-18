# PiPStream Deployment & Auto-Update Guide

This guide explains how to deploy PiPStream to your friends with automatic update support.

---

## 📋 Table of Contents

1. [One-Time Setup](#one-time-setup)
2. [Building a Release](#building-a-release)
3. [Publishing to GitHub](#publishing-to-github)
4. [Sharing with Friends](#sharing-with-friends)
5. [How Auto-Updates Work](#how-auto-updates-work)
6. [Troubleshooting](#troubleshooting)

---

## 🔧 One-Time Setup

### Prerequisites

You need the following tools installed:

1. **.NET 8.0 SDK** (already have this)
2. **NuGet CLI** - Download from https://www.nuget.org/downloads
   - Extract `nuget.exe` and add to PATH, or place in project folder
3. **GitHub Account** - Create a public repository for PiPStream
4. **Git** - For version control

### GitHub Repository Setup

1. **Create a new GitHub repository**:
   ```
   Name: PiPStream
   Description: Multi-platform Picture-in-Picture streaming viewer
   Visibility: Public (required for Squirrel auto-updates)
   ```

2. **Initialize repository** (if not already done):
   ```powershell
   cd C:\Users\Zanzi\TOOLS\PiPTool\PiPCrunchy
   git init
   git add .
   git commit -m "Initial commit - PiPStream v2.0.3"
   git branch -M main
   git remote add origin https://github.com/YourUsername/PiPStream.git
   git push -u origin main
   ```

3. **Update UpdateService.cs**:
   - Open `Services\UpdateService.cs`
   - Change line 12 from:
     ```csharp
     private const string GitHubRepoUrl = "https://github.com/YourUsername/PiPStream";
     ```
   - To your actual GitHub URL:
     ```csharp
     private const string GitHubRepoUrl = "https://github.com/Zanzi/PiPStream"; // Example
     ```

4. **Update PiPStream.nuspec**:
   - Open `PiPStream.nuspec`
   - Update placeholders:
     - `<authors>Your Name</authors>` → Your name
     - `<projectUrl>` → Your GitHub repo URL
     - `<iconUrl>` → Your GitHub repo icon URL
     - `<licenseUrl>` → Your GitHub repo license URL

---

## 🏗️ Building a Release

### Method 1: PowerShell Script (Recommended)

1. Open PowerShell as Administrator
2. Navigate to project directory:
   ```powershell
   cd C:\Users\Zanzi\TOOLS\PiPTool\PiPCrunchy
   ```

3. Run build script:
   ```powershell
   .\build-release.ps1 -Version "2.0.3"
   ```

4. Script will:
   - Clean previous builds
   - Restore packages
   - Build Release configuration
   - Publish self-contained executable
   - Create NuGet package
   - Create Squirrel installer

5. Output files in `.\Releases\`:
   - `Setup.exe` - Installer your friends download
   - `PiPStream-2.0.3-full.nupkg` - Full package
   - `RELEASES` - Update manifest file
   - (Other Squirrel files)

### Method 2: Manual Build

If script fails, manual steps:

```powershell
# 1. Clean
Remove-Item -Path ".\bin\Release" -Recurse -Force
Remove-Item -Path ".\Releases" -Recurse -Force

# 2. Build
dotnet build --configuration Release

# 3. Publish
dotnet publish --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=false

# 4. Create NuGet package
nuget pack PiPStream.nuspec -Version 2.0.3 -OutputDirectory ".\bin\Release"

# 5. Create installer with Squirrel
$squirrel = "C:\Users\Zanzi\.nuget\packages\squirrel.windows\2.0.1\tools\Squirrel.exe"
& $squirrel --releasify ".\bin\Release\PiPStream.2.0.3.nupkg" --releaseDir=".\Releases" --setupIcon=".\Assets\Icon\PiPStream_Icon.ico"
```

---

## 🚀 Publishing to GitHub

### Create a GitHub Release

1. **Go to your GitHub repository**:
   ```
   https://github.com/YourUsername/PiPStream
   ```

2. **Click "Releases" → "Create a new release"**

3. **Fill in release details**:
   - **Tag version**: `v2.0.3` (must match build version)
   - **Release title**: `PiPStream v2.0.3 - Auto-Update Support`
   - **Description**:
     ```markdown
     ## What's New in v2.0.3
     - ✅ Automatic update support
     - ✅ Rebranded to PiPStream with new icon
     - ✅ Fixed WebView2 initialization error
     - ✅ Performance optimizations (60-70% FPS impact reduction)
     - ✅ Support for 7 streaming platforms

     ## Installation
     1. Download `Setup.exe` below
     2. Run the installer
     3. PiPStream will auto-update in the future!

     ## Supported Services
     - Crunchyroll
     - Netflix
     - Disney+
     - Prime Video
     - YouTube
     - Twitch
     - Flixtor
     ```

4. **Upload files**:
   - Drag and drop ALL files from `.\Releases\` folder
   - This includes:
     - Setup.exe
     - RELEASES
     - PiPStream-2.0.3-full.nupkg
     - (All other files Squirrel created)

5. **Publish release**

---

## 👥 Sharing with Friends

### Installation Instructions for Friends

Send your friends this message:

```
Hey! I made a cool app called PiPStream that lets you watch
streaming services in a picture-in-picture window while gaming.

Download and install:
1. Go to: https://github.com/YourUsername/PiPStream/releases/latest
2. Download "Setup.exe"
3. Run Setup.exe (one-click install)
4. Launch PiPStream from Start Menu

The app will automatically update when I release new features!

Supports: Crunchyroll, Netflix, Disney+, Prime Video, YouTube,
Twitch, and Flixtor.
```

### What Happens on Their End

1. They download `Setup.exe` (one-time, ~165 MB)
2. Double-click Setup.exe
3. Installer runs silently for 5-10 seconds
4. PiPStream appears in Start Menu
5. They launch PiPStream
6. On every launch, app silently checks for updates
7. If update available, downloads in background
8. User sees "Update Available" notification
9. Click "Update & Restart" → app updates itself
10. **They NEVER download manually again!**

---

## 🔄 How Auto-Updates Work

### Architecture

```
User's PC:                           Your GitHub:
┌────────────────┐                  ┌──────────────────┐
│  PiPStream.exe │───checks────────→│  RELEASES file   │
│                │                  │  v2.0.3 → v2.0.4 │
│  (v2.0.3)      │                  └──────────────────┘
└────────────────┘                           │
        │                                    │
        │←──────downloads delta package──────┘
        │
        ↓
  Updates to v2.0.4
  Restarts automatically
```

### Update Flow

1. **On App Launch**:
   - UpdateService checks GitHub Releases API
   - Compares current version (2.0.3) with latest (2.0.4)
   - If newer version available, downloads in background

2. **Delta Updates**:
   - Squirrel only downloads what changed (smart!)
   - If v2.0.3 → v2.0.4 only changed 5 MB, downloads 5 MB
   - NOT the entire 165 MB package

3. **Silent Installation**:
   - Update downloads while user browses
   - When ready, shows notification
   - User clicks "Update & Restart"
   - App restarts with new version

4. **Rollback Safety**:
   - Old version kept until new version confirmed working
   - If crash, can rollback automatically

---

## 🎉 Releasing New Features

### Workflow for Pushing Updates

Let's say you added the Opacity Slider feature:

1. **Increment version**:
   - Open `PiPCrunchy.csproj`
   - Change `<AssemblyVersion>2.0.3.0</AssemblyVersion>` to `2.0.4.0`
   - Change `<FileVersion>2.0.3.0</FileVersion>` to `2.0.4.0`

2. **Update CHANGELOG.md**:
   ```markdown
   ## [2.0.4] - 2025-11-18
   - Added opacity/transparency slider to PiP window
   - Hotkey: Ctrl+MouseWheel to adjust opacity
   ```

3. **Build release**:
   ```powershell
   .\build-release.ps1 -Version "2.0.4"
   ```

4. **Commit and push to GitHub**:
   ```powershell
   git add .
   git commit -m "v2.0.4 - Add opacity slider"
   git push
   ```

5. **Create GitHub Release**:
   - Tag: `v2.0.4`
   - Upload all files from `.\Releases\`
   - Publish

6. **DONE!** 🎉
   - Your friends' apps will auto-detect v2.0.4
   - They click "Update & Restart"
   - They get the new opacity slider instantly!

---

## 🛠️ Troubleshooting

### Build Script Errors

**Error**: "nuget: command not found"
- **Fix**: Download NuGet CLI from https://www.nuget.org/downloads
- Place `nuget.exe` in project folder or add to PATH

**Error**: "Squirrel.exe not found"
- **Fix**: Ensure Squirrel.Windows package is restored
- Run: `dotnet restore`

**Error**: "Access denied" when running script
- **Fix**: Run PowerShell as Administrator

### Update Check Errors

**Error**: "Failed to check for updates"
- **Cause**: GitHub repo URL incorrect in UpdateService.cs
- **Fix**: Verify GitHub URL matches your actual repository

**Error**: "Update download failed"
- **Cause**: GitHub Release files incomplete
- **Fix**: Ensure ALL files from `.\Releases\` are uploaded to GitHub Release

### User Installation Issues

**Error**: "App won't install"
- **Cause**: Windows SmartScreen blocking unsigned app
- **Fix**: Tell user to click "More info" → "Run anyway"
- **Long-term**: Consider code-signing certificate ($)

**Error**: "Update not detected"
- **Cause**: RELEASES file not uploaded or incorrect format
- **Fix**: Re-upload entire `.\Releases\` folder contents to GitHub

---

## 📊 Release Checklist

Use this checklist for every release:

### Pre-Release
- [ ] All code committed to Git
- [ ] Version incremented in .csproj
- [ ] CHANGELOG.md updated
- [ ] Tested locally (no crashes)

### Build
- [ ] Run `.\build-release.ps1 -Version "X.X.X"`
- [ ] Verify `.\Releases\Setup.exe` exists
- [ ] Verify `.\Releases\RELEASES` file exists

### GitHub Release
- [ ] Create new release with tag `vX.X.X`
- [ ] Upload ALL files from `.\Releases\`
- [ ] Write release notes
- [ ] Publish release

### Post-Release
- [ ] Test Setup.exe installation on clean PC
- [ ] Verify auto-update works (if updating existing version)
- [ ] Notify friends about new release

---

## 🎯 Pro Tips

### Versioning Strategy

Use semantic versioning: `MAJOR.MINOR.PATCH`

- **MAJOR** (2.x.x): Breaking changes, major redesign
- **MINOR** (x.3.x): New features (opacity slider, hotkeys)
- **PATCH** (x.x.4): Bug fixes, minor tweaks

Examples:
- `2.0.3` → `2.0.4`: Bug fix
- `2.0.4` → `2.1.0`: Added opacity slider feature
- `2.1.0` → `3.0.0`: Complete UI redesign

### Beta Testing

Test updates before releasing to all friends:

1. Create a separate GitHub repo: `PiPStream-Beta`
2. Use beta repo URL in UpdateService.cs for test builds
3. Install beta version on your PC
4. Test update flow
5. Once confirmed, release to main repo

### Monitoring Usage

Optional: Add telemetry to track:
- How many users
- Which features used most
- Crash reports

Use Application Insights (free tier) or custom analytics.

---

## 🔐 Security Considerations

### Code Signing (Optional, $$$)

- Unsigned apps trigger Windows SmartScreen
- Users must click "More info" → "Run anyway"
- **Solution**: Purchase code-signing certificate (~$100-300/year)
  - DigiCert, Sectigo, or Comodo
  - Signs .exe files
  - Users won't see warnings

### Privacy

- Auto-update checks GitHub Releases API (no tracking)
- No data sent to you
- All streaming happens in WebView2 (service's own tracking)
- Completely private and transparent

---

## 📞 Support

If friends have issues:

1. **Check GitHub Issues** - Create issue tracker in repo
2. **Common fixes**:
   - Reinstall WebView2 Runtime
   - Delete `%LocalAppData%\PiPStream` and reinstall
   - Windows Firewall blocking updates → Allow PiPStream.exe

---

## 🎉 Success!

You now have a professional auto-updating application distribution system!

**What you built**:
- ✅ One-click installer for friends
- ✅ Automatic background updates
- ✅ Delta updates (fast downloads)
- ✅ GitHub-hosted distribution (free!)
- ✅ Version management
- ✅ Rollback safety

**Your workflow**:
1. Add feature
2. Run `build-release.ps1`
3. Upload to GitHub Release
4. Friends get update automatically

**Time to deploy new feature**: 5-10 minutes

---

**Happy Deploying!** 🚀
