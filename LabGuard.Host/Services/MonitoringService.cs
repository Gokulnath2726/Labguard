using LabGuard.Host.Data;
using LabGuard.Shared;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LabGuard.Host.Services;

public interface IMonitoringService
{
    Task LogUnauthorizedActivityAsync(UnauthorizedActivity activity);
    Task LogSystemMetricsAsync(SystemMetrics metrics);
    Task<List<UnauthorizedActivity>> GetActivitiesAsync(string deviceId, int limit = 100);
}

public class MonitoringService : IMonitoringService
{
    private readonly LabGuardContext _context;
    private readonly ILogger<MonitoringService> _logger;

    public MonitoringService(LabGuardContext context, ILogger<MonitoringService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task LogUnauthorizedActivityAsync(UnauthorizedActivity activity)
    {
        var entity = new UnauthorizedActivityEntity
        {
            ActivityId = activity.ActivityId,
            DeviceId = activity.DeviceId,
            DetectedAt = activity.DetectedAt,
            ActivityType = (int)activity.ActivityType,
            Details = activity.Details,
            ProcessName = activity.ProcessName,
            WindowTitle = activity.WindowTitle,
            NotifiedAdmin = activity.NotifiedAdmin
        };
        _context.UnauthorizedActivities.Add(entity);
        await _context.SaveChangesAsync();
        _logger.LogWarning($"Activity logged: {activity.ActivityType} on {activity.DeviceId}");
    }

    public async Task LogSystemMetricsAsync(SystemMetrics metrics)
    {
        var entity = new SystemMetricsEntity
        {
            DeviceId = metrics.DeviceId,
            Timestamp = metrics.Timestamp,
            CpuUsage = metrics.CpuUsage,
            MemoryUsage = metrics.MemoryUsage,
            DiskUsage = metrics.DiskUsage,
            ProcessCount = metrics.ProcessCount,
            TopProcesses = JsonSerializer.Serialize(metrics.TopProcesses)
        };
        _context.SystemMetrics.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<UnauthorizedActivity>> GetActivitiesAsync(string deviceId, int limit = 100)
    {
        var entities = await _context.UnauthorizedActivities
            .Where(a => a.DeviceId == deviceId)
            .OrderByDescending(a => a.DetectedAt)
            .Take(limit)
            .ToListAsync();

        return entities.Select(e => new UnauthorizedActivity
        {
            ActivityId = e.ActivityId,
            DeviceId = e.DeviceId,
            DetectedAt = e.DetectedAt,
            ActivityType = (ActivityType)e.ActivityType,
            Details = e.Details,
            ProcessName = e.ProcessName,
            WindowTitle = e.WindowTitle,
            NotifiedAdmin = e.NotifiedAdmin
        }).ToList();
    }
}
