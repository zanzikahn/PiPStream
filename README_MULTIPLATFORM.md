# PiPStream - Multi-Platform Picture-in-Picture Viewer

**Watch ANY streaming service while gaming!**

Now supports **7 streaming platforms**:
- 🎌 **Crunchyroll** - Anime streaming
- 🎬 **Netflix** - Movies and TV shows
- ✨ **Disney+** - Disney, Pixar, Marvel, Star Wars
- 📺 **Prime Video** - Amazon Prime content
- ▶️ **YouTube** - Videos and live streams
- 🎮 **Twitch** - Live gaming and entertainment
- 🎥 **Flixtor** - Movies and shows

![Version](https://img.shields.io/badge/version-2.0.0-blue)
![Platforms](https://img.shields.io/badge/platforms-7-green)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)

---

## 🆕 What's New in v2.0

### Multi-Platform Support
- **7 streaming services** supported out of the box
- Easy **one-click navigation** between platforms
- **Shared login sessions** - login once per service, stay logged in
- **Modern navigation bar** with service buttons

### Enhanced UI
- **Welcome screen** for first-time users
- **Service-specific titles** showing current platform
- **Improved URL display** tracking your current page
- **Better error handling** with helpful messages

---

## 🚀 Quick Start

1. **Launch PiPStream**
2. **Click any service button** (Crunchyroll, Netflix, YouTube, etc.)
3. **Login to that service** (saved automatically)
4. **Browse and select content**
5. **Click "Open Picture-in-Picture"**
6. **Launch your game** - PiP stays on top!

---

## 📱 Streaming Services

### ✅ Fully Working Services

#### Crunchyroll
- **Best for**: Anime fans
- **URL**: https://www.crunchyroll.com
- **Requires**: Crunchyroll account
- **Status**: ✅ **Works perfectly**

#### YouTube
- **Best for**: Videos, music, tutorials, live streams
- **URL**: https://www.youtube.com
- **Free**: No subscription required (YouTube Premium recommended)
- **Status**: ✅ **Works perfectly**

#### Twitch
- **Best for**: Live gaming streams, esports
- **URL**: https://www.twitch.tv
- **Free**: No subscription required (Twitch Turbo optional)
- **Status**: ✅ **Works perfectly**

#### Flixtor
- **Best for**: Movies and series browsing
- **URL**: https://flixtor.to/viplogin
- **Note**: Third-party service, VIP login page
- **Status**: ✅ **Works well**

#### Disney+
- **Best for**: Disney, Marvel, Star Wars content
- **URL**: https://www.disneyplus.com
- **Requires**: Disney+ subscription
- **Status**: ✅ **Works** (may show initial warning, just wait for page to load)

#### Prime Video
- **Best for**: Amazon original series and movies
- **URL**: https://www.primevideo.com
- **Requires**: Amazon Prime membership
- **Status**: ✅ **Works** (may show initial warning, just wait for page to load)

### ⚠️ May Have Initial Warnings

#### Netflix
- **Best for**: Movies and TV shows
- **URL**: https://www.netflix.com
- **Requires**: Netflix subscription
- **Status**: ⚠️ **Variable** - May work or may block depending on region/content
- **Note**: If blocked, use regular browser

---

## ✨ Key Features

### Picture-in-Picture Mode
- Pop-out window that stays on top of games
- Fully resizable and draggable
- Remembers your preferred size and position
- Minimize and close controls

### Session Persistence
- **Login once per service** - sessions saved
- No need to re-login when you restart
- Secure local storage

### Modern Dark Theme
- Easy on the eyes during long gaming sessions
- High contrast for better readability
- Sleek, modern button designs

### Gaming Optimized
- Works with borderless windowed games
- Minimal performance impact
- Task Manager-style topmost behavior

---

## 🎮 Gaming Setup

For best results with games:

### Steam Games
1. Right-click game in library
2. Properties → General → Launch Options
3. Add: `-windowed -noborder`

### Other Games
- Look for "Borderless Window" or "Windowed Fullscreen" in graphics settings

### Why Borderless?
- PiP window stays visible
- Faster Alt-Tab switching
- Better multi-monitor support
- No performance difference

---

## 💡 Usage Tips

### Multiple Services
- Switch between services anytime using the navigation bar
- Each service keeps its own login session
- PiP window shows the current URL from main window

### Best Practices
1. **Login first**: Log into all your services once
2. **Test PiP**: Open PiP before starting your game
3. **Position it**: Find your perfect spot and size
4. **Game time**: Launch game in borderless window mode
5. **Enjoy**: Watch while you play!

### Multi-Monitor Setup
- Main window on primary monitor for browsing
- PiP on secondary monitor while gaming on primary
- Or PiP in corner of gaming monitor

---

## 📦 Installation

### Option 1: Run the Executable (Easiest)
```bash
# Already built? Just run it!
bin\Release\net8.0-windows\win-x64\publish\PiPCrunchy.exe
```

### Option 2: Build from Source
```bash
# Clone or download this repository
cd PiPCrunchy

# Build
dotnet build -c Release

# Run
dotnet run -c Release
```

### Option 3: Create Installer
```bash
# Requires Inno Setup
build-installer.bat
```

---

## 🔧 System Requirements

- **OS**: Windows 10 (1809+) or Windows 11
- **Runtime**: .NET 8.0 (included in self-contained build)
- **WebView2**: Microsoft Edge WebView2 Runtime
  - Pre-installed on Windows 11
  - Auto-prompts for download on Windows 10

---

## 🌐 How It Works

### WebView2 Technology
- Uses Microsoft Edge (Chromium) engine
- Full HTML5/CSS3/JavaScript support
- DRM content playback (Widevine)
- Hardware acceleration enabled

### Session Storage
- All login sessions stored locally in:
  `%LOCALAPPDATA%\PiPCrunchy\WebView2Data\`
- Separate session storage per streaming service
- Secure and private - no data sent anywhere

### Topmost Window
- Standard WPF `Topmost = true`
- Enhanced with Win32 API `SetWindowPos`
- Automatic refresh on window deactivation
- Works with most modern games

---

## ⚠️ Known Limitations

### Exclusive Fullscreen Games
- PiP may not stay on top of games in **exclusive fullscreen** mode
- **Solution**: Use borderless window or windowed fullscreen
- This is a Windows limitation, not a bug

### Streaming Service Requirements
- You need active accounts/subscriptions for paid services
- Some services may detect ad-blockers
- DRM-protected content requires Widevine (included)

### Performance
- WebView2 uses ~200-300 MB RAM per window
- Minimal CPU usage during video playback
- Hardware acceleration reduces GPU load

---

## 🆚 Comparison with Alternatives

### Why PiPStream vs Browser Extensions?
- ✅ Works in **full-screen/borderless games**
- ✅ **Separate window** doesn't minimize with browser
- ✅ **Topmost behavior** - always visible
- ✅ **Multiple services** in one app
- ✅ **Lighter weight** than running full browser

### Why PiPStream vs Second Monitor?
- ✅ Works with **single monitor** setups
- ✅ Can use **alongside** second monitor
- ✅ **Overlay on game** - don't lose game view
- ✅ **Smaller footprint** than full window

---

## 🔒 Privacy & Security

- **No telemetry** - we don't track anything
- **No ads** - completely ad-free
- **Open source** - review the code yourself
- **Local storage** - all data stays on your PC
- **WebView2** follows Microsoft Edge privacy policy

---

## 🐛 Troubleshooting

### "Please select a streaming service first!"
- Click one of the service buttons before opening PiP
- Make sure the page has loaded before clicking PiP

### Service won't load
- Check your internet connection
- Make sure you have an active account/subscription
- Try refreshing by clicking the service button again

### PiP not staying on top
- Make sure your game is in borderless window mode
- Check that PiP window isn't minimized
- Try closing and reopening PiP window

### Video won't play
- Make sure you're logged into the service
- Check if you have an active subscription
- Some content may have regional restrictions
- Try playing in main window first

---

## 🎨 Customization

All streaming service URLs can be customized in `MainWindow.xaml.cs`:

```csharp
private const string CrunchyrollUrl = "https://www.crunchyroll.com";
private const string NetflixUrl = "https://www.netflix.com";
// Add your own custom services!
```

Want to add more services? Just:
1. Add button to `MainWindow.xaml`
2. Add URL constant in `MainWindow.xaml.cs`
3. Add click handler method
4. Rebuild!

---

## 📄 License

MIT License - Free to use, modify, and distribute!

---

## 🙏 Credits

Built with:
- .NET 8.0 & WPF - Microsoft
- WebView2 - Microsoft Edge (Chromium)
- Love for gaming and streaming

---

## 🎉 Enjoy!

Watch your favorite content from **7 different platforms** while gaming.

**One app. Multiple platforms. Pure convenience.**

---

**Made for gamers who love to multitask** 🎮📺

*Version 2.0.0 - Multi-Platform Edition*
