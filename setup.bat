@echo off
REM LabGuard Host Server Setup Script

echo =========================================
echo   LabGuard Host Server Setup
echo =========================================

REM Check if dotnet is installed
where dotnet >nul 2>nul
if %errorlevel% neq 0 (
    echo Error: .NET 8.0 SDK is not installed
    echo Install from: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo Building solution...
dotnet build LabGuard.sln

if %errorlevel% neq 0 (
    echo Build failed!
    pause
    exit /b 1
)

echo.
echo Creating database...
cd LabGuard.Host

REM Check if EF Core tools are installed
where dotnet-ef >nul 2>nul
if %errorlevel% neq 0 (
    echo Installing EF Core tools...
    dotnet tool install --global dotnet-ef
)

echo Running migrations...
dotnet ef database update

if %errorlevel% neq 0 (
    echo Database setup failed!
    pause
    exit /b 1
)

echo.
echo =========================================
echo   Setup Complete!
echo =========================================
echo.
echo To start the server, run:
echo   cd LabGuard.Host
echo   dotnet run
echo.
echo Server will run on: http://localhost:5000
echo.
pause
