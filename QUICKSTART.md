# PiPCrunchy - Quick Start Guide

## Installation & First Run

### Step 1: Build the Application

#### Option A: Using the Build Script (Easiest)
1. Open Command Prompt or PowerShell
2. Navigate to the PiPCrunchy folder:
   ```bash
   cd C:\Users\Zanzi\TOOLS\PiPTool\PiPCrunchy
   ```
3. Run the build script:
   ```bash
   build.bat
   ```
4. Wait for the build to complete
5. Run the application:
   ```bash
   bin\Release\net8.0-windows\win-x64\publish\PiPCrunchy.exe
   ```

#### Option B: Using dotnet CLI
1. Open Command Prompt or PowerShell
2. Navigate to the PiPCrunchy folder
3. Run:
   ```bash
   dotnet restore
   dotnet build -c Release
   dotnet run -c Release
   ```

#### Option C: Using Visual Studio
1. Open `PiPCrunchy.csproj` in Visual Studio 2022
2. Press F5 to build and run
3. Or click Build → Build Solution, then Debug → Start Without Debugging

### Step 2: First Run Setup

When you first launch PiPCrunchy:

1. **WebView2 Check**: If WebView2 Runtime is not installed, you'll see a prompt
   - Click OK and download from the provided link
   - Install WebView2 Runtime
   - Restart PiPCrunchy

2. **Main Window Opens**: You'll see Crunchyroll loading in the main window

3. **Login**: Login to your Crunchyroll account
   - Your session will be saved for future use
   - No need to login again unless you logout

## Using Picture-in-Picture

### Opening PiP Window

1. In the main window, navigate to the anime/video you want to watch
2. Click the **"Open Picture-in-Picture"** button (top-right)
3. A new window will pop up with the same content
4. Position and resize the PiP window as desired

### PiP Window Features

- **Always On Top**: Stays above other windows (in most cases)
- **Draggable**: Click and drag the title bar to move
- **Resizable**: Drag edges or corners to resize
- **Minimizable**: Click the minimize button (─)
- **Closable**: Click the close button (✕)

### Tips for Gaming

**For Steam Games:**
1. Right-click the game in your Steam library
2. Select Properties → General → Launch Options
3. Add: `-windowed -noborder`
4. Launch the game
5. The PiP window will stay on top

**For Other Games:**
- Look for "Borderless Window" or "Windowed Fullscreen" in graphics settings
- This ensures the PiP window stays visible

## Troubleshooting

### "WebView2 Runtime Required" Error
- Download from: https://go.microsoft.com/fwlink/p/?LinkId=2124703
- Install and restart PiPCrunchy

### Build Errors
- Make sure .NET 8.0 SDK is installed: https://dotnet.microsoft.com/download/dotnet/8.0
- Run `dotnet --version` to verify installation
- Try: `dotnet clean` then `dotnet restore` then `dotnet build`

### PiP Not Staying On Top
- Check if your game is in exclusive fullscreen mode
- Switch to borderless window or windowed fullscreen
- Some older games may not support this feature

### Can't See My Changes in Code
- Clean and rebuild: `dotnet clean` then `dotnet build -c Release`
- Or delete `bin` and `obj` folders, then rebuild

## Development Notes

### Project Structure
```
PiPCrunchy/
├── App.xaml & App.xaml.cs          # Application entry point
├── MainWindow.xaml & .cs           # Main browser window
├── PipWindow.xaml & .cs            # Picture-in-Picture window
├── Themes/ModernTheme.xaml         # Color theme and styles
├── Helpers/WindowHelper.cs         # Win32 API for window management
├── Properties/Settings.*           # Application settings
├── PiPCrunchy.csproj               # Project file
├── app.manifest                    # Application manifest
└── README.md                       # Full documentation
```

### Making Changes

**Change Colors:**
- Edit `Themes/ModernTheme.xaml`
- Modify the color values in the `SolidColorBrush` definitions

**Change Default URL:**
- Edit `MainWindow.xaml.cs` and `PipWindow.xaml.cs`
- Modify the `CrunchyrollUrl` constant

**Add Features:**
- Check `PROJECT_JOURNAL.md` for technical documentation
- Main logic is in `MainWindow.xaml.cs` and `PipWindow.xaml.cs`

### Creating an Installer

1. Install Inno Setup: https://jrsoftware.org/isinfo.php
2. Run:
   ```bash
   build-installer.bat
   ```
3. Installer will be created in `Output\PiPCrunchy-Setup.exe`

## Next Steps

- **Customize the UI**: Edit the XAML files to change appearance
- **Add Features**: Check the codebase and extend functionality
- **Create Icon**: Replace `Assets\icon.ico` with your own icon
- **Share**: Build an installer and share with friends

## Support

- Check `README.md` for full documentation
- Check `PROJECT_JOURNAL.md` for technical details
- Open issues on GitHub for bugs or feature requests

---

**Happy watching and gaming!**
