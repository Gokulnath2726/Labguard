using Microsoft.AspNetCore.SignalR.Client;
using LabGuard.Shared;

namespace LabGuard.Client.SignalR;

public class ClientConnection
{
    private readonly string _hostUri;
    private HubConnection? _connection;
    private string _deviceId = Environment.MachineName;
    private readonly ILogger<ClientConnection> _logger;

    public ClientConnection(string hostUri)
    {
        _hostUri = hostUri;
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<ClientConnection>();
    }

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        _connection = new HubConnectionBuilder()
            .WithUrl($"{_hostUri}/hub/client")
            .WithAutomaticReconnect()
            .Build();

        _connection.On<CommandRequest>("ExecuteCommand", OnCommandReceived);

        _logger.LogInformation("Connecting to host...");
        await _connection.StartAsync(cancellationToken);

        var device = new ClientDevice
        {
            DeviceId = _deviceId,
            DeviceName = Environment.MachineName,
            IpAddress = GetLocalIpAddress(),
            Username = Environment.UserName,
            OSVersion = Environment.OSVersion.ToString(),
            IsOnline = true,
            LastHeartbeat = DateTime.UtcNow
        };

        await _connection.InvokeAsync("RegisterDevice", device, cancellationToken);
        _logger.LogInformation("Device registered: {0}", device.DeviceName);
    }

    public async Task SendMetricsAsync(SystemMetrics metrics)
    {
        if (_connection?.State == HubConnectionState.Connected)
        {
            await _connection.InvokeAsync("ReportSystemMetrics", metrics);
        }
    }

    public async Task ReportUnauthorizedActivityAsync(UnauthorizedActivity activity)
    {
        if (_connection?.State == HubConnectionState.Connected)
        {
            await _connection.InvokeAsync("ReportUnauthorizedActivity", activity);
        }
    }

    public async Task<List<CommandRequest>> GetPendingCommandsAsync()
    {
        if (_connection?.State == HubConnectionState.Connected)
        {
            try
            {
                var commands = await _connection.InvokeAsync<List<CommandRequest>>("GetPendingCommands", _deviceId);
                return commands ?? new List<CommandRequest>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending commands");
            }
        }
        return new List<CommandRequest>();
    }

    public async Task SendCommandResponseAsync(CommandResponse response)
    {
        if (_connection?.State == HubConnectionState.Connected)
        {
            await _connection.InvokeAsync("CommandExecuted", response);
        }
    }

    public async Task SendHeartbeatAsync(double cpuUsage, double memoryUsage)
    {
        if (_connection?.State == HubConnectionState.Connected)
        {
            await _connection.InvokeAsync("SendHeartbeat", _deviceId, cpuUsage, memoryUsage);
        }
    }

    private void OnCommandReceived(CommandRequest command)
    {
        _logger.LogInformation("Command received: {0}", command.Type);
    }

    private string GetLocalIpAddress()
    {
        try
        {
            using (var socket = new System.Net.Sockets.Socket(
                System.Net.Sockets.AddressFamily.InterNetwork,
                System.Net.Sockets.SocketType.Dgram, 0))
            {
                socket.Connect("8.8.8.8", 65530);
                var endPoint = socket.LocalEndPoint as System.Net.IPEndPoint;
                return endPoint?.Address.ToString() ?? "0.0.0.0";
            }
        }
        catch
        {
            return "0.0.0.0";
        }
    }
}
