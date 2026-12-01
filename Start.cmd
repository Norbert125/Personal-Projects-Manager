@echo off
rem One-click start for Personal Projects Manager (Windows only, D70).
rem 1) If a ready-made build is in the "app" folder (from the GitHub Release zip), start it.
rem 2) Otherwise build and run from source (needs the .NET 10 SDK with the MAUI workload).
setlocal
cd /d "%~dp0"

if exist "app\Personal Projects Manager.exe" (
    start "" "app\Personal Projects Manager.exe"
    exit /b 0
)

where dotnet >nul 2>nul
if errorlevel 1 (
    echo The .NET 10 SDK was not found.
    echo Either install it from https://dotnet.microsoft.com/download and run "dotnet workload install maui",
    echo or download the ready-made zip from the repository's Releases page and unzip it into an "app" folder here.
    pause
    exit /b 1
)

echo Building and starting Personal Projects Manager. The first time takes a minute...
dotnet run --project "Personal Projects Manager\Personal Projects Manager.csproj" -f net10.0-windows10.0.19041.0 -c Release
if errorlevel 1 pause
