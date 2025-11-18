# PiPCrunchy - Project Development Journal

**Project Goal**: Create a Windows-only Picture-in-Picture tool for watching Crunchyroll while in full-screen Steam games.

**Date Started**: November 7, 2025

---

## Requirements Analysis

### Functional Requirements
1. ✅ Windows-only application using C#
2. ✅ One-step installation for end users
3. ✅ User must be able to log into crunchyroll.com
4. ✅ Main window displays Crunchyroll website
5. ✅ Button to open Picture-in-Picture pop-out window
6. ✅ PiP window stays in foreground (similar to Task Manager)
7. ✅ Modern color theme with clear contrast

### Technical Constraints
- Must work with full-screen Steam games
- Must be user-friendly
- Must maintain topmost status even in fullscreen applications

---

## Research Findings

### 1. Browser Embedding Technology (Completed)

**Decision: Use Microsoft WebView2**

**Rationale:**
- **Official Microsoft Support**: WebView2 is the modern, official solution from Microsoft
- **Built on Chromium**: Uses Microsoft Edge (Chromium) engine - excellent web compatibility
- **Modern Web Standards**: Fully supports HTML5, CSS3, JavaScript ES6+
- **NuGet Package**: Easy installation via `Microsoft.Web.WebView2` package
- **Windows 10/11 Integration**: Runtime often pre-installed or automatically updated
- **Free & Redistributable**: Can bundle runtime with installer
- **Active Development**: Regular updates every 4 weeks from Microsoft

**Alternatives Considered:**
- **CefSharp**: More customizable but larger footprint (~90MB), requires more complex setup
- **Old WebBrowser Control**: Deprecated, uses IE engine - unsuitable for modern websites

**Implementation Notes:**
- Install via NuGet: `Microsoft.Web.WebView2`
- Official docs: https://learn.microsoft.com/en-us/microsoft-edge/webview2/get-started/wpf
- Sample code available in WebView2Samples repository
- Best practices: https://aka.ms/wv2-bestpractices

---

### 2. Topmost Window Behavior Research (Completed)

**Critical Finding: Standard WPF Topmost Has Limitations**

**The Challenge:**
- Standard `Topmost = true` property DOES NOT work with true fullscreen applications
- Steam games running in exclusive fullscreen mode will override standard topmost windows
- User interaction with fullscreen apps takes priority over window topmost settings

**Why This Happens:**
- Fullscreen games use DirectX/OpenGL exclusive mode
- They create a rendering surface that takes complete control of the display
- Standard Windows windowing system is bypassed

**How Other Apps Solve This:**
- **Discord, Steam Overlay, GeForce Experience**: Use DirectX/OpenGL injection
- **Fraps, MSI Afterburner**: Low-level graphics API hooks
- **These are complex solutions requiring graphics API interaction**

**Our Approach:**
We will implement the following multi-layered strategy:

1. **Primary: Standard WPF Topmost** (`Topmost = true`)
   - Works for: Borderless windowed games, desktop applications
   - Simple, reliable for most scenarios

2. **Enhanced: Win32 API SetWindowPos**
   - Use `HWND_TOPMOST` flag via P/Invoke
   - More aggressive than standard WPF Topmost
   - May work better in some scenarios

3. **User Guidance & Expectations**
   - Document in README that exclusive fullscreen games may not work
   - Recommend users set Steam games to "Borderless Window" or "Windowed Fullscreen" mode
   - This is an acceptable limitation given project scope

4. **Future Enhancement Path** (Optional/Advanced)
   - Consider DirectX overlay injection (complex, out of initial scope)
   - Would require separate research and implementation

**Reality Check:**
- Even Task Manager doesn't stay on top of exclusive fullscreen games
- Most overlay solutions (Discord, Steam) use game-specific hooks
- For initial release: Focus on WPF Topmost + Win32 API + user guidance

---

### 3. Architecture Decision

**Framework: WPF (.NET 6 or .NET 8)**

**Reasoning:**
- Modern .NET (not .NET Framework 4.x)
- Better performance
- Single-file deployment options
- Built-in XAML for UI design
- Excellent WebView2 support

**Project Structure:**
```
PiPCrunchy/
├── PiPCrunchy.csproj          # Main project file
├── App.xaml                    # Application entry point
├── App.xaml.cs
├── MainWindow.xaml             # Main browser window
├── MainWindow.xaml.cs
├── PipWindow.xaml              # Picture-in-Picture window
├── PipWindow.xaml.cs
├── Helpers/
│   └── WindowHelper.cs         # Win32 API P/Invoke for topmost
├── Themes/
│   └── ModernTheme.xaml        # Color theme resources
└── Assets/
    └── icon.ico                # Application icon
```

---

## Design Decisions

### Color Theme (Pending Implementation)
- **Primary Background**: Dark theme (#1E1E1E - VS Code dark)
- **Secondary Background**: Slightly lighter (#2D2D2D)
- **Accent Color**: Modern blue (#007ACC)
- **Text Color**: High contrast white (#FFFFFF)
- **Button Hover**: Lighter accent (#1E8AD6)
- **Border**: Subtle gray (#3E3E3E)

### User Experience Flow
1. User launches PiPCrunchy
2. Main window opens with WebView2 loading Crunchyroll
3. User logs into Crunchyroll (session persists in WebView2)
4. User browses and selects content
5. User clicks "Open Picture-in-Picture" button
6. PiP window opens showing the same web content
7. User can resize, position PiP window
8. PiP window stays on top when user switches to Steam game

---

## Technical Implementation Plan

### Phase 1: Project Setup ✅ (Next)
- Create WPF .NET project
- Add WebView2 NuGet package
- Set up basic project structure
- Configure build settings

### Phase 2: Main Window (Pending)
- Design MainWindow.xaml with modern theme
- Embed WebView2 control
- Set initial URL to https://www.crunchyroll.com
- Add "Open PiP" button
- Handle WebView2 initialization

### Phase 3: PiP Window (Pending)
- Create PipWindow.xaml with minimal chrome
- Implement window resizing and dragging
- Set Topmost = true
- Add Win32 API SetWindowPos for enhanced topmost
- Clone or share browser session with main window

### Phase 4: Browser Session Sharing (Pending)
- Research: Can two WebView2 controls share same session?
- Alternative: Navigate PiP window to same URL as main window
- Handle user data directory for persistent login

### Phase 5: Polish & Testing (Pending)
- Apply complete color theme
- Add window state persistence (remember PiP size/position)
- Error handling for WebView2 runtime missing
- Test with Steam games in different modes

### Phase 6: Installer (Pending)
- Create single-file executable or
- Use ClickOnce deployment or
- Create simple MSI installer
- Bundle WebView2 runtime if needed

---

## Known Limitations & Mitigations

### Limitation 1: Exclusive Fullscreen Games
**Issue**: May not stay on top of games in exclusive fullscreen mode
**Mitigation**:
- Document clearly in README
- Recommend borderless windowed mode
- This is industry-standard limitation

### Limitation 2: WebView2 Runtime Required
**Issue**: User must have WebView2 runtime installed
**Mitigation**:
- Bundle runtime with installer (evergreen bootstrapper)
- Or provide clear download link
- Windows 11 has it pre-installed

### Limitation 3: DRM Content Playback
**Issue**: Crunchyroll may use DRM (Widevine)
**Mitigation**:
- WebView2 supports Widevine by default
- Should work out of the box
- Needs testing to confirm

---

## Development Log

### Session 1 - November 7, 2025
- ✅ Analyzed project requirements
- ✅ Researched browser embedding options
- ✅ Researched topmost window behavior
- ✅ Created comprehensive technical plan
- ✅ Documented findings in PROJECT_JOURNAL.md
- ✅ Created complete C# WPF project structure
- ✅ Implemented all core features
- ✅ Fixed build error (OnSizeChanged override issue)
- ✅ Successfully built and published application
- ✅ Output: PiPCrunchy.exe (156 MB self-contained executable)
- ✅ Status: Ready for testing and use

---

## Questions & Decisions Log

**Q1**: WebView2 vs CefSharp?
**A1**: WebView2 - Official Microsoft support, smaller footprint, easier deployment

**Q2**: Can PiP window stay on top of fullscreen games?
**A2**: Only reliably for borderless/windowed mode. Exclusive fullscreen requires DirectX hooks (out of scope for v1)

**Q3**: How to handle Crunchyroll login between main window and PiP?
**A3**: Research needed - WebView2 user data directory sharing. May need to navigate PiP to same session.

**Q4**: .NET Framework vs .NET Core/Modern?
**A4**: Modern .NET (6 or 8) - Better performance, deployment options, future-proof

**Q5**: What about macOS/Linux support?
**A5**: Out of scope - Windows only as per requirements

---

## Next Steps
1. Create C# WPF project with .NET 8
2. Add WebView2 NuGet package
3. Implement basic MainWindow with embedded browser
4. Test Crunchyroll loading and login
5. Implement PipWindow with topmost behavior
6. Test with actual Steam game

---

## Resources & References
- WebView2 Getting Started: https://learn.microsoft.com/en-us/microsoft-edge/webview2/get-started/wpf
- WebView2 Best Practices: https://aka.ms/wv2-bestpractices
- WPF Topmost Issues: https://stackoverflow.com/questions/78089824/
- SetWindowPos API: https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwindowpos

---

**Last Updated**: November 7, 2025
**Status**: Research Complete - Ready for Implementation
