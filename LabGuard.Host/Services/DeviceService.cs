using LabGuard.Host.Data;
using LabGuard.Shared;
using Microsoft.EntityFrameworkCore;

namespace LabGuard.Host.Services;

public interface IDeviceService
{
    Task RegisterDeviceAsync(ClientDevice device);
    Task MarkDeviceOfflineAsync(string deviceId);
    Task<ClientDevice?> GetDeviceAsync(string deviceId);
    Task<List<ClientDevice>> GetAllDevicesAsync();
    Task UpdateHeartbeatAsync(string deviceId, double cpuUsage, double memoryUsage);
    Task UpdateCommandResponseAsync(CommandResponse response);
}

public class DeviceService : IDeviceService
{
    private readonly LabGuardContext _context;
    private readonly ILogger<DeviceService> _logger;

    public DeviceService(LabGuardContext context, ILogger<DeviceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task RegisterDeviceAsync(ClientDevice device)
    {
        var existing = await _context.ClientDevices.FindAsync(device.DeviceId);
        if (existing != null)
        {
            existing.LastHeartbeat = DateTime.UtcNow;
            existing.IsOnline = true;
        }
        else
        {
            var entity = new ClientDeviceEntity
            {
                DeviceId = device.DeviceId,
                DeviceName = device.DeviceName,
                IpAddress = device.IpAddress,
                Username = device.Username,
                OSVersion = device.OSVersion,
                IsOnline = true,
                LastHeartbeat = DateTime.UtcNow,
                CpuUsage = device.CpuUsage,
                MemoryUsage = device.MemoryUsage
            };
            _context.ClientDevices.Add(entity);
        }
        await _context.SaveChangesAsync();
    }

    public async Task MarkDeviceOfflineAsync(string deviceId)
    {
        var device = await _context.ClientDevices.FindAsync(deviceId);
        if (device != null)
        {
            device.IsOnline = false;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<ClientDevice?> GetDeviceAsync(string deviceId)
    {
        var entity = await _context.ClientDevices.FindAsync(deviceId);
        return entity == null ? null : MapToClientDevice(entity);
    }

    public async Task<List<ClientDevice>> GetAllDevicesAsync()
    {
        var entities = await _context.ClientDevices.ToListAsync();
        return entities.Select(MapToClientDevice).ToList();
    }

    public async Task UpdateHeartbeatAsync(string deviceId, double cpuUsage, double memoryUsage)
    {
        var device = await _context.ClientDevices.FindAsync(deviceId);
        if (device != null)
        {
            device.LastHeartbeat = DateTime.UtcNow;
            device.CpuUsage = cpuUsage;
            device.MemoryUsage = memoryUsage;
            device.IsOnline = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateCommandResponseAsync(CommandResponse response)
    {
        var entity = new CommandResponseEntity
        {
            CommandId = response.CommandId,
            DeviceId = response.DeviceId,
            Status = (int)response.Status,
            Result = response.Result,
            ExecutedAt = DateTime.UtcNow
        };
        _context.CommandResponses.Add(entity);
        await _context.SaveChangesAsync();
    }

    private ClientDevice MapToClientDevice(ClientDeviceEntity entity)
    {
        return new ClientDevice
        {
            DeviceId = entity.DeviceId,
            DeviceName = entity.DeviceName,
            IpAddress = entity.IpAddress,
            Username = entity.Username,
            OSVersion = entity.OSVersion,
            LastHeartbeat = entity.LastHeartbeat,
            IsOnline = entity.IsOnline,
            CpuUsage = entity.CpuUsage,
            MemoryUsage = entity.MemoryUsage
        };
    }
}
