# LabGuard - Windows Network Monitoring System

Complete enterprise-grade Windows network monitoring and management solution built with ASP.NET Core and C#.

## Features

✅ **Real-time Device Monitoring** - Track all connected Windows devices in real-time
✅ **Remote Power Management** - Power off, restart, sleep, or lock screens
✅ **Application Blacklisting** - Block unauthorized applications from running
✅ **Website Blocking** - Control access to websites
✅ **Unauthorized Activity Alerts** - Real-time notifications for policy violations
✅ **System Metrics** - CPU, Memory, Disk usage tracking
✅ **Command Execution** - Execute commands on remote devices
✅ **SignalR Real-time Communication** - WebSocket-based instant updates
✅ **Database Persistence** - SQL Server backend for audit trails

## Architecture

```
┌─────────────────────────────────────────┐
│  LabGuard.Host (ASP.NET Core Server)   │
│  - Admin Dashboard                      │
│  - API Endpoints                        │
│  - SignalR Hubs                         │
│  - Database                             │
└────────────┬────────────────────────────┘
             │ WebSocket (SignalR)
    ┌────────┴─────────┬──────────┐
    │                  │          │
┌───▼───┐          ┌──▼──┐    ┌─▼───┐
│Client1│          │Clnt2│    │Clnt3│  (Windows Agent)
│       │          │     │    │     │  - Process Monitoring
└───────┘          └─────┘    └─────┘  - System Metrics
                                        - Command Execution
```

## Project Structure

```
LabGuard.sln
├── LabGuard.Shared/         # Shared DTOs and Models
│   └── Models.cs
├── LabGuard.Host/           # Server Application (ASP.NET Core)
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Data/
│   │   └── LabGuardContext.cs
│   ├── Hubs/
│   │   └── ClientHub.cs
│   ├── Services/
│   │   ├── DeviceService.cs
│   │   ├── CommandService.cs
│   │   ├── MonitoringService.cs
│   │   └── HubContextService.cs
│   └── Controllers/
│       └── ApiControllers.cs
└── LabGuard.Client/         # Client Agent (Windows Service)
    ├── Program.cs
    ├── SignalR/
    │   └── ClientConnection.cs
    └── Services/
        └── ClientServices.cs
```

## Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB or Express)
- Windows 10/11 or Windows Server 2019+

## Setup & Installation

### 1. Build the Solution

```bash
cd /workspaces/Labguard
dotnet build LabGuard.sln
```

### 2. Configure Database

Update connection string in `LabGuard.Host/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LabGuardDb;Trusted_Connection=true;"
  }
}
```

### 3. Run Host Server

```bash
cd LabGuard.Host
dotnet run
```

Server will start on `http://localhost:5000`

### 4. Deploy Client Agent

On each Windows machine to monitor:

```bash
cd LabGuard.Client
dotnet publish -c Release -r win-x64
# Copy published files to target machine and run LabGuard.Client.exe
```

Or run in development:

```bash
cd LabGuard.Client
dotnet run "http://your-host-ip:5000"
```

## API Endpoints

### Devices
- `GET /api/devices` - Get all devices
- `GET /api/devices/{id}` - Get device details
- `GET /api/devices/online` - Get online devices

### Commands
- `POST /api/commands` - Create new command
- `GET /api/commands/{id}` - Get command status

### Monitoring
- `GET /api/monitoring/activities/{deviceId}` - Get unauthorized activities
- `POST /api/monitoring/activity` - Log activity

## SignalR Hubs

### Client Hub (`/hub/client`)
Connected clients receive commands and send metrics

Methods:
- `RegisterDevice(ClientDevice)` - Register new device
- `SendHeartbeat(deviceId, cpu, memory)` - Send system metrics
- `ReportUnauthorizedActivity(activity)` - Report violation
- `ReportSystemMetrics(metrics)` - Report system stats
- `CommandExecuted(response)` - Confirm command completion

### Admin Hub (`/hub/admin`)
Administrators send commands to clients

Methods:
- `SendCommand(command)` - Send command to device
- `BroadcastCommand(command)` - Send to all devices
- `GetAllDevices()` - Get device list

## Command Types

```csharp
enum CommandType
{
    PowerOff,           // Shutdown system (30s delay)
    Restart,            // Restart system (30s delay)
    Sleep,              // Put system to sleep
    LockScreen,         // Lock workstation
    BlockApplication,   // Block application launch
    BlockWebsite,       // Block website access
    KillProcess,        // Terminate process
    GetMetrics          // Request system metrics
}
```

## Example Usage

### Power Off All Devices
```csharp
var command = new CommandRequest
{
    Type = CommandType.PowerOff,
    DeviceId = "*", // Broadcast
    Parameter = "30" // 30 second delay
};
```

### Block Application
```csharp
var command = new CommandRequest
{
    Type = CommandType.BlockApplication,
    DeviceId = "device-id",
    Parameter = "notepad.exe"
};
```

## Database Schema

**ClientDevices**
- DeviceId (PK)
- DeviceName
- IpAddress
- Username
- OSVersion
- LastHeartbeat
- IsOnline
- CpuUsage
- MemoryUsage

**CommandRequests**
- CommandId (PK)
- DeviceId (FK)
- CommandType
- Parameter
- Status
- RetryCount

**UnauthorizedActivities**
- ActivityId (PK)
- DeviceId (FK)
- ActivityType
- Details
- ProcessName
- DetectedAt

**SystemMetrics**
- MetricId (PK)
- DeviceId (FK)
- Timestamp
- CpuUsage
- MemoryUsage
- DiskUsage

## Security Considerations

- [ ] Implement JWT authentication
- [ ] Add encryption for sensitive data
- [ ] Use HTTPS/TLS for all communication
- [ ] Implement audit logging
- [ ] Add rate limiting
- [ ] Validate all command parameters
- [ ] Run clients with limited permissions
- [ ] Implement certificate pinning

## Logging

Both server and clients log to:
- Console output
- Rolling text files in `logs/` directory

## Troubleshooting

**Client can't connect:**
- Verify host is running: `http://localhost:5000`
- Check network connectivity
- Verify firewall rules

**Database errors:**
- Ensure SQL Server is running
- Check connection string
- Run migrations: `dotnet ef database update`

**Command not executing:**
- Check client is online in device list
- Verify command parameters
- Check client logs

## Development

### Running Tests
```bash
dotnet test
```

### Database Migrations
```bash
cd LabGuard.Host
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Publish for Production
```bash
# Server
dotnet publish -c Release -o ./publish/host

# Client
dotnet publish -c Release -r win-x64 -o ./publish/client
```

## License

MIT License - Open source for educational and enterprise use

## Support

For issues and questions, visit the repository issues page.

---

**Version:** 1.0.0
**Last Updated:** 2026-02-07
