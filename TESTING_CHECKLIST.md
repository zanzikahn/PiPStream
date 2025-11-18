# PiPCrunchy - Testing Checklist

Use this checklist to verify all functionality before distribution.

## Pre-Build Checks

- [ ] .NET 8.0 SDK is installed (`dotnet --version`)
- [ ] All source files are present
- [ ] No compile errors in IDE (if using Visual Studio)

## Build Process

- [ ] Run `build.bat` successfully
- [ ] No errors during restore
- [ ] No errors during build
- [ ] No errors during publish
- [ ] Output file exists: `bin\Release\net8.0-windows\win-x64\publish\PiPCrunchy.exe`

## First Launch

- [ ] Application launches without crash
- [ ] WebView2 detection works (shows error if missing)
- [ ] Main window appears with dark theme
- [ ] Crunchyroll loads in main window
- [ ] No console errors or warnings

## Main Window Functionality

- [ ] URL display shows current page
- [ ] Can navigate Crunchyroll normally
- [ ] "Home" button returns to Crunchyroll homepage
- [ ] "Open Picture-in-Picture" button is clickable
- [ ] Window can be resized
- [ ] Window can be minimized
- [ ] Window can be maximized
- [ ] Window can be closed

## Crunchyroll Integration

- [ ] Can login to Crunchyroll account
- [ ] Login session is remembered after closing app
- [ ] Can browse anime catalog
- [ ] Can select a show/episode
- [ ] Video player loads correctly
- [ ] Video plays with audio
- [ ] Video controls work (play, pause, seek, volume)
- [ ] Full-screen video works

## Picture-in-Picture Window

### Opening PiP
- [ ] Click "Open Picture-in-Picture" button
- [ ] PiP window appears
- [ ] PiP window shows same content as main window
- [ ] PiP window has custom title bar
- [ ] PiP window has blue border
- [ ] PiP window appears in bottom-right of screen

### PiP Window Features
- [ ] Window stays on top of other desktop applications
- [ ] Can drag window by title bar
- [ ] Window moves smoothly when dragged
- [ ] Can resize window from edges
- [ ] Can resize window from corners
- [ ] Resize grip is visible
- [ ] Title bar shows "PiP" and current site
- [ ] Minimize button (─) works
- [ ] Close button (✕) works

### PiP Topmost Behavior
- [ ] Stays on top of File Explorer
- [ ] Stays on top of web browsers
- [ ] Stays on top of text editors
- [ ] Stays on top of other applications
- [ ] Re-clicking main PiP button focuses existing window (doesn't create duplicate)

### PiP Video Playback
- [ ] Video plays in PiP window
- [ ] Audio works in PiP window
- [ ] Can control playback in PiP
- [ ] Seeking works in PiP
- [ ] Volume control works in PiP
- [ ] Video quality is good

## Session Persistence

- [ ] Login to Crunchyroll
- [ ] Close application completely
- [ ] Relaunch application
- [ ] Still logged into Crunchyroll (no need to login again)

## Window State Persistence

- [ ] Open PiP window
- [ ] Move PiP to a specific location
- [ ] Resize PiP to a specific size
- [ ] Close PiP window
- [ ] Reopen PiP window
- [ ] Window appears at same location (optional - may need testing)
- [ ] Window has same size (optional - may need testing)

## Gaming Integration

### With Borderless Window Game
- [ ] Launch Steam game in borderless window mode
- [ ] PiP window stays visible
- [ ] PiP window is clickable
- [ ] Video continues playing
- [ ] Can interact with both game and PiP

### With Windowed Fullscreen Game
- [ ] Launch game in windowed fullscreen
- [ ] PiP window stays visible
- [ ] Can interact with PiP

### With Exclusive Fullscreen (Expected Limitation)
- [ ] Launch game in exclusive fullscreen
- [ ] PiP window may not be visible (this is expected)
- [ ] Alt-Tab shows PiP is still running
- [ ] Switching game to borderless makes PiP visible again

## Multi-Monitor Setup (If Available)

- [ ] Move PiP to secondary monitor
- [ ] PiP works correctly on secondary monitor
- [ ] PiP stays on top on secondary monitor
- [ ] Can watch on secondary while gaming on primary

## Error Handling

### WebView2 Missing
- [ ] Uninstall WebView2 Runtime (or test on VM without it)
- [ ] Launch PiPCrunchy
- [ ] Clear error message appears
- [ ] Message includes download link
- [ ] Application closes gracefully

### Network Issues
- [ ] Disconnect internet
- [ ] Launch application
- [ ] Crunchyroll shows appropriate error
- [ ] Reconnect internet
- [ ] Can reload page and continue

### Malformed URL
- [ ] Try navigating to invalid URL (if possible)
- [ ] Application handles error gracefully
- [ ] No crash

## Performance

- [ ] Application starts quickly (< 5 seconds)
- [ ] UI is responsive
- [ ] Video playback is smooth (60 FPS)
- [ ] No lag when moving PiP window
- [ ] No lag when resizing PiP window
- [ ] CPU usage is reasonable (check Task Manager)
- [ ] Memory usage is reasonable (< 500MB typical)

## UI/UX Quality

### Visual Design
- [ ] Dark theme is applied correctly
- [ ] Text is clearly readable (high contrast)
- [ ] Buttons have clear labels
- [ ] Hover effects work on buttons
- [ ] Button click effects work
- [ ] Border colors are visible
- [ ] No visual glitches or artifacts

### Usability
- [ ] All controls are intuitive
- [ ] Tooltips appear on hover (if implemented)
- [ ] Window dragging feels natural
- [ ] Window resizing feels natural
- [ ] No confusion about what buttons do

## Edge Cases

- [ ] Opening PiP while already open (should focus, not duplicate)
- [ ] Closing main window while PiP is open (PiP closes too)
- [ ] Minimizing main window while PiP is open (PiP stays visible)
- [ ] Rapid clicking of PiP button (no crashes)
- [ ] Very small PiP window size (still usable)
- [ ] Very large PiP window size (works correctly)
- [ ] Moving PiP partially off-screen (handles gracefully)

## Installation Testing (If Installer Created)

- [ ] Install Inno Setup
- [ ] Run `build-installer.bat`
- [ ] Installer is created in `Output\` folder
- [ ] Run installer on test system
- [ ] Installation completes successfully
- [ ] Desktop shortcut created (if selected)
- [ ] Start menu entry created
- [ ] Application launches from shortcuts
- [ ] Uninstaller works correctly
- [ ] Uninstaller removes all files
- [ ] Uninstaller removes shortcuts

## Platform Testing

### Windows 11
- [ ] Application works on Windows 11
- [ ] WebView2 is pre-installed
- [ ] All features work correctly

### Windows 10
- [ ] Application works on Windows 10 (1809+)
- [ ] WebView2 detection works
- [ ] WebView2 download prompt works (if needed)
- [ ] All features work after WebView2 install

## Documentation Review

- [ ] README.md is clear and accurate
- [ ] QUICKSTART.md has correct instructions
- [ ] All build instructions work as written
- [ ] Troubleshooting section is helpful
- [ ] No typos or formatting issues

## Final Checks

- [ ] No crash scenarios found
- [ ] All core features work
- [ ] Performance is acceptable
- [ ] User experience is smooth
- [ ] Documentation is complete
- [ ] Ready for personal use
- [ ] Ready for distribution (if desired)

---

## Issues Found During Testing

Use this section to note any issues:

### Issue 1:
**Description**:
**Severity**: (Critical / High / Medium / Low)
**Steps to Reproduce**:
**Expected**:
**Actual**:
**Status**: (Fixed / In Progress / Deferred)

### Issue 2:
**Description**:
**Severity**:
**Steps to Reproduce**:
**Expected**:
**Actual**:
**Status**:

---

## Test Summary

**Date Tested**: _________________
**Tested By**: _________________
**Platform**: Windows [ 10 / 11 ]
**Overall Status**: [ Pass / Fail / Needs Work ]

**Notes**:


---

**Ready for Production**: [ Yes / No / With Conditions ]

**Conditions (if any)**:


