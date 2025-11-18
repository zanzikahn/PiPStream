# PiPStream - Stream Picture-in-Picture

A Windows desktop application that allows you to watch Crunchyroll, Netflix, Disney+, Prime Video, YouTube, Twitch, and Flixtor in a Picture-in-Picture window that stays on top while you play games or use other applications.

![Version](https://img.shields.io/badge/version-1.0.0-blue)
![Platform](https://img.shields.io/badge/platform-Windows-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)

## Features

- **Full Browser Experience**: Complete Crunchyroll website with login support
- **Picture-in-Picture Mode**: Pop-out window that stays on top of other applications
- **Persistent Sessions**: Your login stays active between sessions
- **Modern UI**: Dark theme with high contrast for better readability
- **Customizable Size**: Resize and position the PiP window anywhere on your screen
- **Position Memory**: Window remembers your preferred size and position
- **Minimal Chrome**: Clean, distraction-free viewing experience in PiP mode

## System Requirements

- **Operating System**: Windows 10 (version 1809 or later) or Windows 11
- **Runtime**: .NET 8.0 Runtime (included with installer)
- **WebView2**: Microsoft Edge WebView2 Runtime
  - Pre-installed on Windows 11
  - May need to be installed on Windows 10 (automatic prompt on first launch)

## Installation

### Easy Installation (Recommended)

1. Download the latest `PiPStream-Setup.exe` from the [Releases](https://github.com/yourusername/PiPStream/releases) page
2. Run the installer
3. Follow the on-screen instructions
4. Launch PiPStream from the Start Menu or Desktop shortcut

That's it! The installer will automatically install all required dependencies.

### Manual Installation

If you prefer to build from source:

1. Ensure you have [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed
2. Clone this repository:
   ```bash
   git clone https://github.com/yourusername/PiPStream.git
   cd PiPStream
   ```
3. Build the project:
   ```bash
   dotnet build -c Release
   ```
4. Run the application:
   ```bash
   dotnet run -c Release
   ```

## Usage

### Getting Started

1. **Launch PiPStream**: Open the application from your Start Menu or Desktop
2. **Login to Crunchyroll**: The main window will load Crunchyroll - login with your account
3. **Browse Content**: Navigate to the anime or show you want to watch
4. **Open Picture-in-Picture**: Click the "Open Picture-in-Picture" button in the top bar
5. **Position Window**: Drag the PiP window to your preferred location and resize as needed
6. **Launch Your Game**: Start Steam or any other application - the PiP window will stay on top

### Controls

**Main Window:**
- **Home Button**: Return to Crunchyroll homepage
- **Open Picture-in-Picture**: Launch the PiP window with current page

**PiP Window:**
- **Drag Title Bar**: Move the window anywhere on screen
- **Resize**: Drag from any edge or corner to resize
- **Minimize**: Click the minimize button (─) in the title bar
- **Close**: Click the close button (✕) in the title bar

### Tips for Best Experience

1. **Steam Games**: For best results, run Steam games in **Borderless Window** or **Windowed Fullscreen** mode
   - Right-click game in Steam → Properties → General → Launch Options
   - Add: `-windowed -noborder` or check in-game graphics settings

2. **Multiple Monitors**: PiP works great on secondary monitors while gaming on primary

3. **Session Persistence**: You only need to login once - your session is saved

4. **Keyboard Shortcuts**: Use Crunchyroll's built-in keyboard shortcuts (Space for play/pause, etc.)

## Important Limitations

### Fullscreen Games

The PiP window uses Windows' topmost window feature, which works with:
- ✅ Borderless windowed games
- ✅ Windowed fullscreen games
- ✅ Desktop applications
- ✅ Most modern games

However, it may **NOT** stay on top of:
- ❌ Games running in **exclusive fullscreen mode**
- ❌ Some older DirectX/OpenGL games

**Why?** Exclusive fullscreen mode bypasses the Windows window manager entirely. Solutions like Discord or Steam overlay use DirectX injection, which is beyond the scope of this application.

**Solution**: Simply switch your game to borderless window or windowed fullscreen mode. This is a common recommendation for multi-tasking with games anyway, and most modern games support it.

### DRM Content

Crunchyroll uses Widevine DRM for content protection, which is fully supported by WebView2. You should have no issues playing DRM-protected content.

## Privacy & Data

- **No Telemetry**: This application does not collect or send any data about your usage
- **Local Storage Only**: All data (login sessions, window positions) is stored locally on your computer
- **WebView2**: Uses Microsoft Edge WebView2, which follows Microsoft's privacy policies
- **Open Source**: Full source code is available for review

## Troubleshooting

### "WebView2 Runtime Required" Error

**Solution**: Download and install [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703)

### PiP Window Not Staying On Top

**Cause**: Your game is likely in exclusive fullscreen mode

**Solution**:
1. Switch game to borderless window or windowed fullscreen
2. For Steam games: Right-click → Properties → General → Launch Options → Add `-windowed -noborder`
3. Or check the game's graphics settings for window mode options

### Can't Login to Crunchyroll

**Solution**:
1. Make sure you have a stable internet connection
2. Try clicking the "Home" button to reload Crunchyroll
3. Clear the application data:
   - Close PiPStream
   - Navigate to: `%LOCALAPPDATA%\PiPStream\WebView2Data`
   - Delete the folder
   - Restart PiPStream and login again

### Video Not Playing

**Solution**:
1. Ensure you have an active Crunchyroll subscription (if required for content)
2. Check that Widevine DRM is enabled (should be automatic)
3. Try using the main window first, then open PiP once video is playing

## Building from Source

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (optional, but recommended)
- Windows 10/11

### Build Steps

```bash
# Clone the repository
git clone https://github.com/yourusername/PiPStream.git
cd PiPStream

# Restore dependencies
dotnet restore

# Build
dotnet build -c Release

# Run
dotnet run -c Release
```

### Creating an Installer

```bash
# Publish as self-contained executable
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

# The executable will be in: bin\Release\net8.0-windows\win-x64\publish\
```

For a proper installer, you can use:
- [WiX Toolset](https://wixtoolset.org/) for MSI installers
- [Inno Setup](https://jrsoftware.org/isinfo.php) for setup executables
- [NSIS](https://nsis.sourceforge.io/) for custom installers

## Technical Details

### Architecture

- **Framework**: WPF (.NET 8.0)
- **Browser Engine**: Microsoft Edge WebView2 (Chromium-based)
- **Window Management**: Win32 API via P/Invoke for enhanced topmost behavior
- **Session Storage**: WebView2 user data directory in `%LOCALAPPDATA%\PiPStream`

### Key Technologies

- **WebView2**: Modern Chromium-based browser control
- **WPF**: Windows Presentation Foundation for native Windows UI
- **Win32 API**: SetWindowPos for topmost window behavior
- **XAML**: Declarative UI design with modern styling

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Disclaimer

This application is not affiliated with, endorsed by, or sponsored by Crunchyroll LLC or any of its subsidiaries. All trademarks and registered trademarks are the property of their respective owners.

This is an independent project created for personal use and convenience. Users must have their own Crunchyroll account and subscription to access content.

## Support

If you encounter any issues or have suggestions:
- Open an issue on [GitHub Issues](https://github.com/yourusername/PiPStream/issues)
- Check existing issues for solutions
- Provide detailed information about your system and the problem

## Acknowledgments

- Microsoft for WebView2 and .NET
- Chromium Project for the browser engine
- The WPF community for excellent documentation and examples

---

**Made with ❤️ for anime fans who game**

*Version 1.0.0 - November 2025*
