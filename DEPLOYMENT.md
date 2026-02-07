# LabGuard - Production Deployment Guide

## Deployment Checklist

- [ ] Security hardening (SSL/TLS, authentication)
- [ ] Database backup strategy
- [ ] Monitoring and alerting setup
- [ ] Rate limiting and DDoS protection
- [ ] Load balancing (if multi-server)
- [ ] Logging and audit trails
- [ ] Disaster recovery plan

## 1. Server Deployment (Host)

### Option A: Docker Compose (Recommended for Quick Start)

```bash
# Clone repository
git clone https://github.com/yourusername/LabGuard.git
cd LabGuard

# Start with Docker Compose
docker-compose up -d

# Check status
docker-compose ps

# View logs
docker-compose logs -f labguard-host

# Stop
docker-compose down
```

### Option B: Manual Deployment on Windows Server

```powershell
# 1. Install prerequisites
# - .NET 8.0 Runtime
# - SQL Server 2019+

# 2. Build project
git clone https://github.com/yourusername/LabGuard.git
cd LabGuard
dotnet build -c Release

# 3. Publish
dotnet publish LabGuard.Host -c Release -o C:\LabGuard\Host

# 4. Create Windows Service
cd C:\LabGuard\Host
nssm install LabGuardHost "C:\LabGuard\Host\LabGuard.Host.exe"
nssm start LabGuardHost

# Check status
nssm status LabGuardHost

# View logs
Get-EventLog -LogName Application -Source LabGuardHost -Newest 50
```

### Option C: IIS Deployment

```powershell
# 1. Install IIS and ASP.NET Core Hosting Bundle

# 2. Publish
dotnet publish LabGuard.Host -c Release -o C:\inetpub\wwwroot\labguard

# 3. Create IIS Application
# - Set Application Pool to 'No Managed Code'
# - Physical path to published folder
# - Binding: http://your-domain.com:5000

# 4. Verify
# Visit: http://your-domain.com:5000/swagger
```

## 2. Client Deployment

### Batch Deployment Script

```powershell
# deploy-clients.ps1
$hostUrl = "http://192.168.1.100:5000"
$clients = @("PC001", "PC002", "PC003")  # Computer names in domain

foreach ($client in $clients) {
    Write-Host "Deploying to $client..."
    
    # Copy files
    Copy-Item -Path ".\LabGuard.Client\bin\Release\net8.0-windows-x64\publish\*" `
              -Destination "\\$client\c$\LabGuard" -Recurse -Force
    
    # Install as service
    Invoke-Command -ComputerName $client -ScriptBlock {
        param($hostUrl)
        $nssm = "C:\LabGuard\nssm.exe"
        & $nssm install LabGuardClient "C:\LabGuard\LabGuard.Client.exe" $hostUrl
        & $nssm start LabGuardClient
    } -ArgumentList $hostUrl
    
    Write-Host "$client deployed!"
}
```

### Group Policy Deployment (Active Directory)

```powershell
# 1. Package client as MSI (using WiX or similar)

# 2. Deploy via GPO:
# - Computer Configuration > Software Installation
# - Select LabGuardClient.msi
# - Configure Install Behavior: "Assigned" or "Published"
# - Install/Uninstall on login/logout

# 3. GPO Settings:
# Scope: OUs with workstations
# Filters: Security groups for managed devices
```

## 3. Security Hardening

### Enable HTTPS

```csharp
// In Program.cs
app.UseHsts();
app.UseHttpsRedirection();
```

```json
// appsettings.json
{
  "Urls": "https://0.0.0.0:5001;http://0.0.0.0:5000"
}
```

### Add JWT Authentication

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]))
        };
    });
```

### Rate Limiting

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", config =>
    {
        config.PermitLimit = 100;
        config.Window = TimeSpan.FromMinutes(1);
    });
});

app.UseRateLimiter();
```

## 4. Database Configuration

### Production SQL Server Setup

```sql
-- Create login and user
CREATE LOGIN LabGuardApp WITH PASSWORD = 'SecurePassword123!@#';
CREATE USER LabGuardApp FOR LOGIN LabGuardApp;

-- Set permissions
ALTER ROLE db_owner ADD MEMBER LabGuardApp;

-- Create indexes for performance
CREATE INDEX IX_Activities_DeviceDate ON UnauthorizedActivities(DeviceId, DetectedAt DESC);
CREATE INDEX IX_Commands_Device ON CommandRequests(DeviceId, Status);

-- Setup backup
BACKUP DATABASE LabGuardDb TO DISK = 'D:\Backups\LabGuard_Daily.bak';

-- Setup maintenance plans
-- Index rebuilds weekly
-- Statistics updates daily
-- Log backups every 30 minutes
```

### Update Connection String

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-sql-server.domain.com;Database=LabGuardDb;User Id=LabGuardApp;Password=SecurePassword123!@#;TrustServerCertificate=false;Encrypt=true;"
  }
}
```

## 5. Monitoring & Logging

### Application Insights Integration

```csharp
builder.Services.AddApplicationInsightsTelemetry(
    builder.Configuration.GetConnectionString("ApplicationInsights"));
```

### Structured Logging

```csharp
builder.Host.UseSerilog((context, config) =>
{
    config
        .MinimumLevel.Information()
        .WriteTo.Console()
        .WriteTo.File(
            path: "/logs/labguard-.txt",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30)
        .WriteTo.ApplicationInsights(
            TelemetryConfiguration.Active,
            TelemetryConverter.Traces);
});
```

### Log Aggregation

Use ELK Stack / Splunk / Azure Monitor:

```json
{
  "Serilog": {
    "WriteTo": [
      {
        "Name": "Splunk",
        "Args": {
          "host": "localhost",
          "port": 8088,
          "token": "YOUR-HEC-TOKEN"
        }
      }
    ]
  }
}
```

## 6. Scaling & Load Balancing

### Horizontal Scaling (Multiple Hosts)

```yaml
# Kubernetes Deployment
apiVersion: apps/v1
kind: Deployment
metadata:
  name: labguard-host
spec:
  replicas: 3
  selector:
    matchLabels:
      app: labguard-host
  template:
    metadata:
      labels:
        app: labguard-host
    spec:
      containers:
      - name: labguard-host
        image: labguard/host:latest
        ports:
        - containerPort: 5000
        env:
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: dbconnection
              key: connection-string
        - name: ASPNETCORE_ENVIRONMENT
          value: Production
```

### Azure Service Bus for Distributed Commands

```csharp
services.AddLogging(config =>
{
    config.AddConsole();
    config.AddApplicationInsights();
});

// Use Service Bus instead of SignalR for large scale
services.AddMessaging(options =>
{
    options.ConnectionString = configuration.GetConnectionString("ServiceBus");
});
```

## 7. Backup & Disaster Recovery

### Automated Backups

```powershell
# backup.ps1
$SqlInstance = "prod-sql-server"
$Database = "LabGuardDb"
$BackupPath = "\\backup-server\sql-backups"

Add-PSSnapin SqlServerSnapin100

# Full backup
Backup-SqlDatabase -ServerInstance $SqlInstance -Database $Database -BackupFile "$BackupPath\{0}_Full_{1:yyyyMMddHHmm}.bak" -BackupAction Database

# Transaction log backup every 30 minutes
$schedule = New-Object -ComObject Schedule.Service
$task = $schedule.NewTask(0)
$task.Triggers.Create(2)  # ID_TRIGGER_LOGON
$task.Actions.Create(0).Path = "powershell.exe"
$schedule.GetFolder("\").RegisterTaskDefinition("LabGuard-LogBackup", $task, 6, $null, $null, 3)
```

## 8. High Availability Setup

### SQL Server Always On Availability Groups

```sql
-- Setup AG with automatic failover
CREATE AVAILABILITY GROUP LabGuardAG
  WITH (
    AUTOMATED_BACKUP_PREFERENCE = SECONDARY,
    FAILURE_CONDITION_LEVEL = 3
  )
FOR DATABASE LabGuardDb
REPLICA ON
  'primary-sql-server' WITH (
    ENDPOINT_URL = 'TCP://primary-sql-server:5022',
    AVAILABILITY_MODE = SYNCHRONOUS_COMMIT,
    FAILOVER_MODE = AUTOMATIC),
  'secondary-sql-server' WITH (
    ENDPOINT_URL = 'TCP://secondary-sql-server:5022',
    AVAILABILITY_MODE = SYNCHRONOUS_COMMIT,
    FAILOVER_MODE = AUTOMATIC);
```

### Application Server Redundancy

- Minimum 2 host servers
- Load balancer (nginx/HAProxy/Azure LB)
- Shared database with automatic failover
- Redis cache for session sharing

## 9. Performance Optimization

### Database Query Optimization

```csharp
// Add query caching
services.AddResponseCaching();

// Add output compression
app.UseResponseCompression();

// Use async/await for all DB operations
```

### Client Connection Pooling

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Min Pool Size=10;Max Pool Size=100;Pooling=true;"
  }
}
```

## 10. Compliance & Auditing

### Audit Trail

```csharp
// Log all admin actions
public class AuditMiddleware
{
    private readonly RequestDelegate _next;

    public async Task InvokeAsync(HttpContext context)
    {
        var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
        
        _logger.LogInformation(
            "Admin Action: {Method} {Path} by {User} at {Time}",
            context.Request.Method,
            context.Request.Path,
            context.User.Identity?.Name,
            DateTime.UtcNow);
        
        await _next(context);
    }
}
```

### GDPR Compliance

- [ ] Encrypt personally identifiable information
- [ ] Implement data retention policies
- [ ] Allow user data export
- [ ] Implement right to be forgotten

---

## Support & Troubleshooting

**Service won't start?**
- Check Event Viewer for errors
- Verify database connection string
- Check port availability

**SignalR connection drops?**
- Verify firewall allows WebSocket
- Check network latency
- Review connection logs

**High CPU usage?**
- Profile database queries
- Check for memory leaks
- Review SignalR message frequency

---

**Version**: 1.0.0  
**Last Updated**: 2026-02-07
