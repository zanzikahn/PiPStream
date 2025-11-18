@echo off
REM Build and package PiPCrunchy with Inno Setup
REM Requires Inno Setup to be installed: https://jrsoftware.org/isinfo.php

echo ========================================
echo PiPCrunchy Installer Build Script
echo ========================================
echo.

REM First, build the application
call build.bat
if %errorlevel% neq 0 (
    echo ERROR: Build failed
    pause
    exit /b 1
)

echo.
echo [4/4] Creating installer with Inno Setup...
echo.

REM Check if Inno Setup is installed
set INNO_SETUP="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if not exist %INNO_SETUP% (
    echo ERROR: Inno Setup not found at %INNO_SETUP%
    echo Please install Inno Setup from: https://jrsoftware.org/isinfo.php
    echo Or update the path in this script.
    pause
    exit /b 1
)

REM Compile the installer
%INNO_SETUP% installer.iss
if %errorlevel% neq 0 (
    echo ERROR: Installer creation failed
    pause
    exit /b 1
)

echo.
echo ========================================
echo INSTALLER BUILD SUCCESSFUL!
echo ========================================
echo.
echo Installer location:
echo   Output\PiPCrunchy-Setup.exe
echo.
pause
