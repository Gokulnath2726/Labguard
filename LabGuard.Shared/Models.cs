using System;
using System.Collections.Generic;

namespace LabGuard.Shared
{
    // DTO Models for communication
    public class ClientDevice
    {
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string OSVersion { get; set; } = string.Empty;
        public DateTime LastHeartbeat { get; set; }
        public bool IsOnline { get; set; }
        public double CpuUsage { get; set; }
        public double MemoryUsage { get; set; }
    }

    public class MonitoringConfig
    {
        public string DeviceId { get; set; } = string.Empty;
        public List<string> BlacklistedApps { get; set; } = new();
        public List<string> BlacklistedWebsites { get; set; } = new();
        public List<string> WhitelistedApps { get; set; } = new();
        public bool EnableMonitoring { get; set; } = true;
        public int MonitoringInterval { get; set; } = 5000; // milliseconds
    }

    public class CommandRequest
    {
        public string CommandId { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public CommandType Type { get; set; }
        public string Parameter { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int RetryCount { get; set; } = 0;
    }

    public class CommandResponse
    {
        public string CommandId { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public CommandStatus Status { get; set; }
        public string Result { get; set; } = string.Empty;
        public DateTime ExecutedAt { get; set; }
    }

    public class UnauthorizedActivity
    {
        public string ActivityId { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public DateTime DetectedAt { get; set; }
        public ActivityType ActivityType { get; set; }
        public string Details { get; set; } = string.Empty;
        public string ProcessName { get; set; } = string.Empty;
        public string WindowTitle { get; set; } = string.Empty;
        public bool NotifiedAdmin { get; set; }
    }

    public class SystemMetrics
    {
        public string DeviceId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public double CpuUsage { get; set; }
        public double MemoryUsage { get; set; }
        public double DiskUsage { get; set; }
        public int ProcessCount { get; set; }
        public List<ProcessInfo> TopProcesses { get; set; } = new();
    }

    public class ProcessInfo
    {
        public string ProcessName { get; set; } = string.Empty;
        public int ProcessId { get; set; }
        public double CpuUsage { get; set; }
        public double MemoryUsage { get; set; }
    }

    public class Notification
    {
        public string NotificationId { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
        public SeverityLevel Severity { get; set; }
    }

    public enum CommandType
    {
        PowerOff,
        Restart,
        Sleep,
        LockScreen,
        BlockApplication,
        BlockWebsite,
        AllowApplication,
        AllowWebsite,
        UpdateConfig,
        GetMetrics,
        KillProcess,
        ClearCache
    }

    public enum CommandStatus
    {
        Pending,
        InProgress,
        Success,
        Failed,
        Timeout
    }

    public enum ActivityType
    {
        UnauthorizedAppLaunch,
        UnauthorizedWebsite,
        SystemChange,
        FileAccess,
        NetworkActivity,
        RegistryModification
    }

    public enum NotificationType
    {
        UnauthorizedActivity,
        CommandExecuted,
        DeviceOffline,
        SystemAlert,
        HighResourceUsage
    }

    public enum SeverityLevel
    {
        Low,
        Medium,
        High,
        Critical
    }
}
