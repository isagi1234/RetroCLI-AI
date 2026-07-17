@echo off
REM RetroCLI-AI Installation Script

echo.
echo =========================================
echo RetroCLI-AI Installation
echo =========================================
echo.

setlocal enabledelayedexpansion

set INSTALL_DIR=%USERPROFILE%\RetroCLI-AI
set BUILD_DIR=build
set DIST_DIR=dist

echo Creating installation directory: %INSTALL_DIR%
if not exist "%INSTALL_DIR%" mkdir "%INSTALL_DIR%"

echo.
echo Building CLI...
cd %BUILD_DIR%
call build.bat
cd ..

if not exist "%DIST_DIR%\ai.exe" (
    echo ERROR: Build failed
    exit /b 1
)

echo.
echo Copying files to installation directory...
copy "%DIST_DIR%\ai.exe" "%INSTALL_DIR%\" >nul

echo.
echo =========================================
echo Installation Complete!
echo =========================================
echo.
echo Installation directory: %INSTALL_DIR%
echo Usage: ai "your query here"
echo.
