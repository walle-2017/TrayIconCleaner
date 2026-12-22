@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (echo .NET Framework compiler not found.& pause & exit /b 1)
"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /out:TrayIconCleaner.exe ..\src\TrayIconCleaner.cs
if errorlevel 1 (pause & exit /b 1)
echo Build successful: TrayIconCleaner.exe
pause
