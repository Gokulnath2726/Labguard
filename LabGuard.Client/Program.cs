using LabGuard.Client.Services;
using LabGuard.Client.SignalR;
using Serilog;

namespace LabGuard.Client;

class Program
{
    static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File("logs/labguard-client-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        Log.Information("LabGuard Client Agent starting...");

        try
        {
            var hostUri = args.Length > 0 ? args[0] : "http://localhost:5000";

            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };

            var client = new LabGuardClient(hostUri);
            await client.ConnectAsync(cts.Token);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}

public class LabGuardClient
{
    private readonly string _hostUri;
    private readonly ClientConnection _connection;
    private readonly ProcessMonitor _processMonitor;
    private readonly SystemMetricsCollector _metricsCollector;
    private readonly CommandExecutor _commandExecutor;
    private readonly ILogger<LabGuardClient> _logger;

    public LabGuardClient(string hostUri)
    {
        _hostUri = hostUri;
        _connection = new ClientConnection(hostUri);
        _processMonitor = new ProcessMonitor();
        _metricsCollector = new SystemMetricsCollector();
        _commandExecutor = new CommandExecutor();

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<LabGuardClient>();
    }

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        await _connection.ConnectAsync(cancellationToken);

        var monitoringTask = MonitoringLoopAsync(cancellationToken);
        var commandCheckTask = CommandCheckLoopAsync(cancellationToken);

        await Task.WhenAll(monitoringTask, commandCheckTask);
    }

    private async Task MonitoringLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var metrics = _metricsCollector.GetMetrics();
                await _connection.SendMetricsAsync(metrics);

                var unauthorized = _processMonitor.CheckForUnauthorizedApps();
                foreach (var activity in unauthorized)
                {
                    await _connection.ReportUnauthorizedActivityAsync(activity);
                }

                await Task.Delay(5000, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in monitoring loop");
                await Task.Delay(5000, cancellationToken);
            }
        }
    }

    private async Task CommandCheckLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var pendingCommands = await _connection.GetPendingCommandsAsync();
                foreach (var command in pendingCommands)
                {
                    var result = await _commandExecutor.ExecuteCommandAsync(command);
                    await _connection.SendCommandResponseAsync(result);
                }

                await Task.Delay(2000, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in command check loop");
                await Task.Delay(2000, cancellationToken);
            }
        }
    }
}
