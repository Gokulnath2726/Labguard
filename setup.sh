#!/bin/bash

# LabGuard Host Server Setup Script

echo "=========================================="
echo "  LabGuard Host Server Setup"
echo "=========================================="

# Check if .NET SDK is installed
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET 8.0 SDK is not installed"
    echo "Install from: https://dotnet.microsoft.com/download"
    exit 1
fi

echo "Building solution..."
dotnet build LabGuard.sln

if [ $? -ne 0 ]; then
    echo "Build failed!"
    exit 1
fi

echo ""
echo "Creating database..."
cd LabGuard.Host

# Check if EF Core tools are installed
if ! command -v dotnet-ef &> /dev/null; then
    echo "Installing EF Core tools..."
    dotnet tool install --global dotnet-ef
fi

# Remove old database if it exists
rm -f LabGuard.db 2>/dev/null

echo "Running migrations..."
dotnet ef database update

if [ $? -ne 0 ]; then
    echo "Database setup failed!"
    exit 1
fi

echo ""
echo "=========================================="
echo "  Setup Complete!"
echo "=========================================="
echo ""
echo "To start the server, run:"
echo "  cd LabGuard.Host"
echo "  dotnet run"
echo ""
echo "Server will run on: http://localhost:5000"
echo ""
