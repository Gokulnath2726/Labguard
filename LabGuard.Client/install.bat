@echo off
REM LabGuard Installation Script for Windows

echo =========================================
echo   LabGuard Client Agent Installation
echo =========================================

if "%1"=="" (
    echo Usage: install.bat ^<HOST_URL^>
    echo Example: install.bat http://192.168.1.100:5000
    pause
    exit /b 1
)

set HOST_URL=%1
set INSTALL_DIR=C:\Program Files\LabGuard
set SERVICE_NAME=LabGuardClient

echo Installing to: %INSTALL_DIR%
echo Host URL: %HOST_URL%

REM Create installation directory
mkdir "%INSTALL_DIR%" 2>nul

REM Copy files (assumes publish folder exists)
echo Copying application files...
xcopy /E /Y "LabGuard.Client\bin\Release\net8.0-windows\win-x64\publish\*" "%INSTALL_DIR%\"

REM Create config file
echo Creating configuration...
(
echo {
echo   "HostUrl": "%HOST_URL%",
echo   "LogLevel": "Information"
echo }
) > "%INSTALL_DIR%\config.json"

REM Create batch file for running as service
echo @echo off > "%INSTALL_DIR%\run.bat"
echo cd /d "%INSTALL_DIR%" >> "%INSTALL_DIR%\run.bat"
echo LabGuard.Client.exe "%HOST_URL%" >> "%INSTALL_DIR%\run.bat"
echo pause >> "%INSTALL_DIR%\run.bat"

REM Install as Windows Service using NSSM (if available)
where nssm >nul 2>nul
if %ERRORLEVEL% EQU 0 (
    echo Installing as Windows Service...
    nssm install %SERVICE_NAME% "%INSTALL_DIR%\LabGuard.Client.exe" "%HOST_URL%"
    nssm start %SERVICE_NAME%
    echo Service installed and started!
) else (
    echo NSSM not found. To install as service, download NSSM from https://nssm.cc/
    echo Or run manually: %INSTALL_DIR%\run.bat
)

echo.
echo Installation complete!
echo.
echo To uninstall the service, run:
echo   nssm remove %SERVICE_NAME% confirm
echo.
pause
