@echo off
cd /d "%~dp0"
start /wait "" TrayIconCleaner.exe --uninstall
if errorlevel 1 (echo Uninstall failed.& pause & exit /b 1)
echo Startup entry removed and stop requested.
pause
