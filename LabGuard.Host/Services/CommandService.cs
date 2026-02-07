using LabGuard.Host.Data;
using LabGuard.Shared;
using Microsoft.EntityFrameworkCore;

namespace LabGuard.Host.Services;

public interface ICommandService
{
    Task CreateCommandAsync(CommandRequest command);
    Task<CommandRequest?> GetCommandAsync(string commandId);
    Task<List<CommandRequest>> GetPendingCommandsAsync(string deviceId);
}

public class CommandService : ICommandService
{
    private readonly LabGuardContext _context;
    private readonly ILogger<CommandService> _logger;

    public CommandService(LabGuardContext context, ILogger<CommandService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task CreateCommandAsync(CommandRequest command)
    {
        var entity = new CommandRequestEntity
        {
            CommandId = command.CommandId,
            DeviceId = command.DeviceId,
            CommandType = (int)command.Type,
            Parameter = command.Parameter,
            CreatedAt = DateTime.UtcNow,
            Status = (int)CommandStatus.Pending,
            RetryCount = 0
        };
        _context.CommandRequests.Add(entity);
        await _context.SaveChangesAsync();
        _logger.LogInformation($"Command created: {command.CommandId}");
    }

    public async Task<CommandRequest?> GetCommandAsync(string commandId)
    {
        var entity = await _context.CommandRequests.FindAsync(commandId);
        return entity == null ? null : MapToCommandRequest(entity);
    }

    public async Task<List<CommandRequest>> GetPendingCommandsAsync(string deviceId)
    {
        var entities = await _context.CommandRequests
            .Where(c => c.DeviceId == deviceId && c.Status == (int)CommandStatus.Pending)
            .ToListAsync();
        return entities.Select(MapToCommandRequest).ToList();
    }

    private CommandRequest MapToCommandRequest(CommandRequestEntity entity)
    {
        return new CommandRequest
        {
            CommandId = entity.CommandId,
            DeviceId = entity.DeviceId,
            Type = (CommandType)entity.CommandType,
            Parameter = entity.Parameter,
            CreatedAt = entity.CreatedAt,
            RetryCount = entity.RetryCount
        };
    }
}
