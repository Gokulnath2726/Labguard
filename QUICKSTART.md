# QUICK START GUIDE - LabGuard

## 5-Minute Setup

### Prerequisites
- Windows 10/11 or Windows Server
- .NET 8.0 SDK installed
- SQL Server (LocalDB or Express Edition)

### Step 1: Build Everything
```bash
cd /workspaces/Labguard
dotnet build LabGuard.sln
```

### Step 2: Start the Host Server
```bash
cd LabGuard.Host
dotnet run
```

Visit: http://localhost:5000

### Step 3: Run Client Agent (On Windows Machine)
```bash
cd LabGuard.Client
dotnet run http://localhost:5000
```

In a few seconds, the device should appear in the host server!

---

## Commands to Test

### Via PowerShell (from host machine):

```powershell
# Get all devices
curl http://localhost:5000/api/devices

# Get online devices
curl http://localhost:5000/api/devices/online

# Send power off command
$command = @{
    type = 1
    deviceId = "YOUR-DEVICE-ID"
    parameter = "30"
    commandId = [guid]::NewGuid().ToString()
    createdAt = [datetime]::UtcNow
    retryCount = 0
} | ConvertTo-Json

curl -Method POST `
  -Uri "http://localhost:5000/api/commands" `
  -ContentType "application/json" `
  -Body $command
```

---

## Docker Deployment

```bash
# Start everything with Docker Compose
docker-compose up -d

# Check status
docker-compose ps

# View logs
docker-compose logs -f labguard-host

# Stop
docker-compose down
```

Server will be at: http://localhost:5000

---

## File Structure After Build

```
LabGuard/
├── LabGuard.Host
│   ├── bin/Release/net8.0/     (Server executable)
│   └── LabGuard.db              (Database file)
├── LabGuard.Client
│   ├── bin/Release/net8.0-windows-x64/   (Client executable)
│   └── logs/                    (Client logs)
└── logs/
    └── labguard-*.txt           (Server logs)
```

---

## Troubleshooting

**Client shows offline?**
- Check if it can reach host: ping host-ip
- Verify firewall allows port 5000
- Check logs for connection errors

**Can't connect to database?**
- Verify SQL Server is running
- Check connection string in appsettings.json
- Run: `sqlcmd -S (localdb)\mssqllocaldb`

**Port 5000 already in use?**
- Change in launchSettings.json
- Or kill process: `netstat -ano | findstr :5000`

---

### Default Credentials
- Database: Windows Authentication (no password needed)
- Admin: No authentication (local network only)

For production, add JWT/OAuth security!
