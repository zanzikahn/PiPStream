# 🎬 PiPCrunchy - Get Started Now!

**Watch Crunchyroll while gaming - it's that simple!**

---

## ⚡ Quick Start (3 Steps)

### Step 1: Build the Application
Open Command Prompt or PowerShell in this folder and run:
```bash
build.bat
```

### Step 2: Run PiPCrunchy
```bash
bin\Release\net8.0-windows\win-x64\publish\PiPCrunchy.exe
```

### Step 3: Use It!
1. Login to Crunchyroll in the main window
2. Click "Open Picture-in-Picture" button
3. Play your game - PiP stays on top!

---

## 📋 What You Need

### Required (Must Have)
- ✅ **Windows 10** (version 1809+) or **Windows 11**
- ✅ **.NET 8.0 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- ✅ **WebView2 Runtime** - Auto-detects and prompts if missing

### Optional (Nice to Have)
- 💾 **Inno Setup** - For creating installer - [Download here](https://jrsoftware.org/isinfo.php)
- 🎨 **Icon file** - Create your own or download one

---

## 📁 Project Files Overview

### 🎯 Core Application
- `App.xaml` & `App.xaml.cs` - Application startup
- `MainWindow.xaml` & `.cs` - Main browser window
- `PipWindow.xaml` & `.cs` - Picture-in-Picture window
- `Themes/ModernTheme.xaml` - Dark theme styling
- `Helpers/WindowHelper.cs` - Window management (Win32 API)

### ⚙️ Configuration
- `PiPCrunchy.csproj` - Project configuration
- `app.manifest` - Windows settings
- `Properties/Settings.*` - User preferences storage

### 🔨 Build & Deploy
- `build.bat` - Build the application
- `build-installer.bat` - Create installer
- `installer.iss` - Installer configuration (Inno Setup)

### 📚 Documentation
- `README.md` - Full documentation (start here!)
- `QUICKSTART.md` - Quick build & run guide
- `PROJECT_JOURNAL.md` - Technical research & decisions
- `PROJECT_SUMMARY.md` - Complete project overview
- `TESTING_CHECKLIST.md` - Test all features
- `GET_STARTED.md` - This file!

### 📄 Other
- `LICENSE` - MIT License
- `.gitignore` - Git exclusions

---

## 🎮 Gaming Tips

### For Best Results with Steam Games:

1. **Right-click game** in Steam library
2. **Properties** → **General** → **Launch Options**
3. **Add**: `-windowed -noborder`
4. **Launch game** - PiP will stay on top!

### Other Games:
Look for **"Borderless Window"** or **"Windowed Fullscreen"** in game settings.

---

## 🔧 Troubleshooting

### Build Fails?
- Make sure .NET 8.0 SDK is installed: `dotnet --version`
- Try: `dotnet clean` then run `build.bat` again

### "WebView2 Runtime Required" Error?
- Download: https://go.microsoft.com/fwlink/p/?LinkId=2124703
- Install and restart PiPCrunchy

### PiP Not Staying On Top?
- Your game is likely in **exclusive fullscreen mode**
- Switch to **borderless window** or **windowed fullscreen**

---

## 🎨 Customization

### Change Colors
Edit `Themes/ModernTheme.xaml` and modify color values:
```xaml
<SolidColorBrush x:Key="PrimaryBackground" Color="#1E1E1E"/>
<SolidColorBrush x:Key="AccentColor" Color="#007ACC"/>
```

### Add an Icon
1. Create or download an .ico file
2. Save as `Assets/icon.ico`
3. Uncomment the icon line in `PiPCrunchy.csproj`
4. Rebuild

---

## 📦 Create Installer

1. Install [Inno Setup](https://jrsoftware.org/isinfo.php)
2. Run: `build-installer.bat`
3. Find installer: `Output/PiPCrunchy-Setup.exe`
4. Share with friends!

---

## 📖 Learn More

- **Full Documentation**: See `README.md`
- **Technical Details**: See `PROJECT_JOURNAL.md`
- **Complete Overview**: See `PROJECT_SUMMARY.md`
- **Testing Guide**: See `TESTING_CHECKLIST.md`

---

## ✨ Features Included

✅ Full Crunchyroll browser integration
✅ Persistent login sessions
✅ Picture-in-Picture mode
✅ Always-on-top window
✅ Modern dark theme
✅ Draggable, resizable PiP window
✅ Position/size memory
✅ Minimal, clean design
✅ One-step installer support

---

## 🎯 Next Steps

1. **Build it** - Run `build.bat`
2. **Test it** - Launch and try Crunchyroll
3. **Use it** - Watch anime while gaming!
4. **Customize** - Change colors, add icon
5. **Share** - Create installer and share!

---

## 💡 Pro Tips

- **Session Persistence**: Login once, stay logged in
- **Multiple Monitors**: Use PiP on secondary while gaming on primary
- **Window Size**: Find your perfect PiP size - it's remembered!
- **Task Manager Style**: PiP uses same topmost tech as Task Manager
- **Borderless is Best**: Most modern games support borderless window mode

---

## ⚠️ Known Limitations

**Exclusive Fullscreen Games**: PiP may not stay on top of games in true exclusive fullscreen mode. This is a Windows limitation that even Discord and Steam overlays face (they use DirectX injection).

**Solution**: Use borderless window or windowed fullscreen mode instead - works perfectly and is recommended for multi-tasking anyway!

---

## 🤝 Support

Found a bug? Have a suggestion?
- Check `README.md` troubleshooting section
- Review `TESTING_CHECKLIST.md` for known issues
- Create a GitHub issue (if project is on GitHub)

---

## 📜 License

MIT License - Free to use, modify, and distribute!

See `LICENSE` file for details.

---

## 🙏 Acknowledgments

Built with:
- **.NET 8.0** & **WPF** - Microsoft
- **WebView2** - Microsoft Edge Chromium
- **Inno Setup** - Jordan Russell
- **Your Creativity** - You!

---

**Made with ❤️ for anime fans who game**

*Now go build it and enjoy your anime while gaming!*

---

## 🚀 Command Reference

```bash
# Build the application
build.bat

# Run the application
bin\Release\net8.0-windows\win-x64\publish\PiPCrunchy.exe

# Create installer (requires Inno Setup)
build-installer.bat

# Clean build
dotnet clean
dotnet restore
dotnet build -c Release

# Check .NET version
dotnet --version
```

---

**Ready? Let's Go!**

Open your terminal and type: `build.bat`

🎉 That's it - you're on your way to watching anime while gaming! 🎮📺
