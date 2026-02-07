using Microsoft.AspNetCore.Mvc;
using LabGuard.Host.Services;
using LabGuard.Shared;

namespace LabGuard.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly IDeviceService _deviceService;
    private readonly ILogger<DevicesController> _logger;

    public DevicesController(IDeviceService deviceService, ILogger<DevicesController> logger)
    {
        _deviceService = deviceService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClientDevice>>> GetAllDevices()
    {
        var devices = await _deviceService.GetAllDevicesAsync();
        return Ok(devices);
    }

    [HttpGet("{deviceId}")]
    public async Task<ActionResult<ClientDevice>> GetDevice(string deviceId)
    {
        var device = await _deviceService.GetDeviceAsync(deviceId);
        if (device == null)
            return NotFound();
        return Ok(device);
    }

    [HttpGet("online")]
    public async Task<ActionResult<List<ClientDevice>>> GetOnlineDevices()
    {
        var devices = await _deviceService.GetAllDevicesAsync();
        return Ok(devices.Where(d => d.IsOnline).ToList());
    }
}

[ApiController]
[Route("api/[controller]")]
public class CommandsController : ControllerBase
{
    private readonly ICommandService _commandService;
    private readonly ILogger<CommandsController> _logger;

    public CommandsController(ICommandService commandService, ILogger<CommandsController> logger)
    {
        _commandService = commandService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<CommandRequest>> CreateCommand([FromBody] CommandRequest command)
    {
        await _commandService.CreateCommandAsync(command);
        return CreatedAtAction(nameof(GetCommand), new { commandId = command.CommandId }, command);
    }

    [HttpGet("{commandId}")]
    public async Task<ActionResult<CommandRequest>> GetCommand(string commandId)
    {
        var command = await _commandService.GetCommandAsync(commandId);
        if (command == null)
            return NotFound();
        return Ok(command);
    }
}

[ApiController]
[Route("api/[controller]")]
public class MonitoringController : ControllerBase
{
    private readonly IMonitoringService _monitoringService;
    private readonly ILogger<MonitoringController> _logger;

    public MonitoringController(IMonitoringService monitoringService, ILogger<MonitoringController> logger)
    {
        _monitoringService = monitoringService;
        _logger = logger;
    }

    [HttpGet("activities/{deviceId}")]
    public async Task<ActionResult<List<UnauthorizedActivity>>> GetActivities(string deviceId, [FromQuery] int limit = 100)
    {
        var activities = await _monitoringService.GetActivitiesAsync(deviceId, limit);
        return Ok(activities);
    }

    [HttpPost("activity")]
    public async Task<IActionResult> LogActivity([FromBody] UnauthorizedActivity activity)
    {
        activity.ActivityId = Guid.NewGuid().ToString();
        await _monitoringService.LogUnauthorizedActivityAsync(activity);
        return Ok();
    }
}
