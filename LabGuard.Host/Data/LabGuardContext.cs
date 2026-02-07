using Microsoft.EntityFrameworkCore;
using LabGuard.Shared;

namespace LabGuard.Host.Data;

public class LabGuardContext : DbContext
{
    public LabGuardContext(DbContextOptions<LabGuardContext> options) : base(options) { }

    public DbSet<ClientDeviceEntity> ClientDevices => Set<ClientDeviceEntity>();
    public DbSet<CommandRequestEntity> CommandRequests => Set<CommandRequestEntity>();
    public DbSet<CommandResponseEntity> CommandResponses => Set<CommandResponseEntity>();
    public DbSet<UnauthorizedActivityEntity> UnauthorizedActivities => Set<UnauthorizedActivityEntity>();
    public DbSet<MonitoringConfigEntity> MonitoringConfigs => Set<MonitoringConfigEntity>();
    public DbSet<SystemMetricsEntity> SystemMetrics => Set<SystemMetricsEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ClientDeviceEntity>().HasKey(e => e.DeviceId);
        modelBuilder.Entity<ClientDeviceEntity>().HasIndex(e => e.IpAddress);

        modelBuilder.Entity<CommandRequestEntity>().HasKey(e => e.CommandId);
        modelBuilder.Entity<CommandRequestEntity>().HasIndex(e => e.DeviceId);

        modelBuilder.Entity<CommandResponseEntity>().HasKey(e => e.ResponseId);
        modelBuilder.Entity<CommandResponseEntity>().HasIndex(e => e.CommandId);

        modelBuilder.Entity<UnauthorizedActivityEntity>().HasKey(e => e.ActivityId);
        modelBuilder.Entity<UnauthorizedActivityEntity>().HasIndex(e => e.DeviceId);
        modelBuilder.Entity<UnauthorizedActivityEntity>().HasIndex(e => e.DetectedAt);

        modelBuilder.Entity<MonitoringConfigEntity>().HasKey(e => e.ConfigId);
        modelBuilder.Entity<MonitoringConfigEntity>().HasIndex(e => e.DeviceId);
    }
}

public class ClientDeviceEntity
{
    public string DeviceId { get; set; } = Guid.NewGuid().ToString();
    public string DeviceName { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string OSVersion { get; set; } = string.Empty;
    public DateTime LastHeartbeat { get; set; } = DateTime.UtcNow;
    public bool IsOnline { get; set; }
    public double CpuUsage { get; set; }
    public double MemoryUsage { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}

public class CommandRequestEntity
{
    public string CommandId { get; set; } = Guid.NewGuid().ToString();
    public string DeviceId { get; set; } = string.Empty;
    public int CommandType { get; set; }
    public string Parameter { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Status { get; set; } = 0;
    public int RetryCount { get; set; }
}

public class CommandResponseEntity
{
    public string ResponseId { get; set; } = Guid.NewGuid().ToString();
    public string CommandId { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public int Status { get; set; }
    public string Result { get; set; } = string.Empty;
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
}

public class UnauthorizedActivityEntity
{
    public string ActivityId { get; set; } = Guid.NewGuid().ToString();
    public string DeviceId { get; set; } = string.Empty;
    public DateTime DetectedAt { get; set; } = DateTime.UtcNow;
    public int ActivityType { get; set; }
    public string Details { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string WindowTitle { get; set; } = string.Empty;
    public bool NotifiedAdmin { get; set; }
}

public class MonitoringConfigEntity
{
    public string ConfigId { get; set; } = Guid.NewGuid().ToString();
    public string DeviceId { get; set; } = string.Empty;
    public string BlacklistedApps { get; set; } = string.Empty; // JSON
    public string BlacklistedWebsites { get; set; } = string.Empty; // JSON
    public bool EnableMonitoring { get; set; } = true;
    public int MonitoringInterval { get; set; } = 5000;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class SystemMetricsEntity
{
    public string MetricId { get; set; } = Guid.NewGuid().ToString();
    public string DeviceId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public double CpuUsage { get; set; }
    public double MemoryUsage { get; set; }
    public double DiskUsage { get; set; }
    public int ProcessCount { get; set; }
    public string TopProcesses { get; set; } = string.Empty; // JSON
}
