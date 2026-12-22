@echo off
cd /d "%~dp0"
if not exist TrayIconCleaner.exe (echo Run Build.cmd first.& pause & exit /b 1)
start /wait "" TrayIconCleaner.exe --install
if errorlevel 1 (echo Installation failed.& pause & exit /b 1)
echo Installed and started. Keep this folder in its current location.
pause
