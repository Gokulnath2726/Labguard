using Microsoft.AspNetCore.SignalR;
using LabGuard.Host.Hubs;

namespace LabGuard.Host.Services;

public interface IHubContextService
{
    Task SendToClientAsync(string deviceId, string method, object? arg1 = null);
    Task SendToAllAsync(string method, object? arg1 = null);
}

public class HubContextService : IHubContextService
{
    private readonly IHubContext<AdminHub> _adminHubContext;
    private readonly IHubContext<ClientHub> _clientHubContext;

    public HubContextService(IHubContext<AdminHub> adminHubContext, IHubContext<ClientHub> clientHubContext)
    {
        _adminHubContext = adminHubContext;
        _clientHubContext = clientHubContext;
    }

    public async Task SendToClientAsync(string deviceId, string method, object? arg1 = null)
    {
        if (arg1 != null)
            await _clientHubContext.Clients.User(deviceId).SendAsync(method, arg1);
        else
            await _clientHubContext.Clients.User(deviceId).SendAsync(method);
    }

    public async Task SendToAllAsync(string method, object? arg1 = null)
    {
        if (arg1 != null)
            await _clientHubContext.Clients.All.SendAsync(method, arg1);
        else
            await _clientHubContext.Clients.All.SendAsync(method);
    }
}
