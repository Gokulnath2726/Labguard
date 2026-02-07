using Microsoft.AspNetCore.SignalR;
using LabGuard.Shared;
using LabGuard.Host.Services;

namespace LabGuard.Host.Hubs;

public class ClientHub : Hub
{
    private readonly IDeviceService _deviceService;
    private readonly IMonitoringService _monitoringService;
    private readonly ILogger<ClientHub> _logger;

    public ClientHub(IDeviceService deviceService, IMonitoringService monitoringService, ILogger<ClientHub> logger)
    {
        _deviceService = deviceService;
        _monitoringService = monitoringService;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation($"Client connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation($"Client disconnected: {Context.ConnectionId}");
        await _deviceService.MarkDeviceOfflineAsync(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task RegisterDevice(ClientDevice device)
    {
        try
        {
            device.DeviceId = Context.ConnectionId;
            device.LastHeartbeat = DateTime.UtcNow;
            device.IsOnline = true;

            await _deviceService.RegisterDeviceAsync(device);
            await Clients.All.SendAsync("DeviceConnected", device);

            _logger.LogInformation($"Device registered: {device.DeviceName}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering device");
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    public async Task SendHeartbeat(string deviceId, double cpuUsage, double memoryUsage)
    {
        try
        {
            await _deviceService.UpdateHeartbeatAsync(deviceId, cpuUsage, memoryUsage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing heartbeat");
        }
    }

    public async Task ReportUnauthorizedActivity(UnauthorizedActivity activity)
    {
        try
        {
            activity.ActivityId = Guid.NewGuid().ToString();
            await _monitoringService.LogUnauthorizedActivityAsync(activity);
            await Clients.All.SendAsync("UnauthorizedActivityDetected", activity);

            _logger.LogWarning($"Unauthorized activity detected on {activity.DeviceId}: {activity.Details}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reporting unauthorized activity");
        }
    }

    public async Task ReportSystemMetrics(SystemMetrics metrics)
    {
        try
        {
            await _monitoringService.LogSystemMetricsAsync(metrics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reporting metrics");
        }
    }

    public async Task CommandExecuted(CommandResponse response)
    {
        try
        {
            await _deviceService.UpdateCommandResponseAsync(response);
            await Clients.All.SendAsync("CommandCompleted", response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing command response");
        }
    }
}

public class AdminHub : Hub
{
    private readonly ICommandService _commandService;
    private readonly IDeviceService _deviceService;
    private readonly ILogger<AdminHub> _logger;

    public AdminHub(ICommandService commandService, IDeviceService deviceService, ILogger<AdminHub> logger)
    {
        _commandService = commandService;
        _deviceService = deviceService;
        _logger = logger;
    }

    public async Task SendCommand(CommandRequest command)
    {
        try
        {
            command.CommandId = Guid.NewGuid().ToString();
            command.CreatedAt = DateTime.UtcNow;

            await _commandService.CreateCommandAsync(command);

            var device = await _deviceService.GetDeviceAsync(command.DeviceId);
            if (device?.IsOnline == true)
            {
                await Clients.User(command.DeviceId).SendAsync("ExecuteCommand", command);
            }

            _logger.LogInformation($"Command sent to {command.DeviceId}: {command.Type}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending command");
            await Clients.Caller.SendAsync("CommandError", ex.Message);
        }
    }

    public async Task BroadcastCommand(CommandRequest command)
    {
        try
        {
            var devices = await _deviceService.GetAllDevicesAsync();
            foreach (var device in devices.Where(d => d.IsOnline))
            {
                command.DeviceId = device.DeviceId;
                command.CommandId = Guid.NewGuid().ToString();
                await SendCommand(command);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting command");
        }
    }

    public async Task<List<ClientDevice>> GetAllDevices()
    {
        return await _deviceService.GetAllDevicesAsync();
    }
}
