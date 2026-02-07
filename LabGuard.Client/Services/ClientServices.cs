using System.Diagnostics;
using LabGuard.Shared;

namespace LabGuard.Client.Services;

public class ProcessMonitor
{
    private readonly List<string> _blacklistedApps = new() { "notepad.exe", "calc.exe" };
    private readonly HashSet<string> _monitoredProcesses = new();
    private readonly ILogger<ProcessMonitor> _logger;

    public ProcessMonitor()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<ProcessMonitor>();
    }

    public List<UnauthorizedActivity> CheckForUnauthorizedApps()
    {
        var activities = new List<UnauthorizedActivity>();
        var currentProcesses = Process.GetProcesses();

        foreach (var process in currentProcesses)
        {
            try
            {
                var processName = Path.GetFileName(process.ProcessName).ToLower();

                if (_blacklistedApps.Any(app => app.Equals(processName, StringComparison.OrdinalIgnoreCase)))
                {
                    if (!_monitoredProcesses.Contains(process.Id.ToString()))
                    {
                        var activity = new UnauthorizedActivity
                        {
                            ActivityId = Guid.NewGuid().ToString(),
                            DeviceId = Environment.MachineName,
                            DetectedAt = DateTime.UtcNow,
                            ActivityType = ActivityType.UnauthorizedAppLaunch,
                            Details = $"Blacklisted application launched: {processName}",
                            ProcessName = process.ProcessName,
                            WindowTitle = process.MainWindowTitle,
                            NotifiedAdmin = false
                        };

                        activities.Add(activity);
                        _monitoredProcesses.Add(process.Id.ToString());

                        _logger.LogWarning("Unauthorized app detected: {0}", processName);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error monitoring process");
            }
        }

        return activities;
    }

    public void AddBlacklistedApp(string appName)
    {
        _blacklistedApps.Add(appName.ToLower());
    }

    public void RemoveBlacklistedApp(string appName)
    {
        _blacklistedApps.Remove(appName.ToLower());
    }
}

public class SystemMetricsCollector
{
    private readonly PerformanceCounter _cpuCounter;
    private readonly PerformanceCounter _ramCounter;
    private readonly ILogger<SystemMetricsCollector> _logger;

    public SystemMetricsCollector()
    {
        _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        _ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<SystemMetricsCollector>();
    }

    public SystemMetrics GetMetrics()
    {
        try
        {
            var cpuUsage = _cpuCounter.NextValue();
            var memoryUsage = _ramCounter.NextValue();
            var processes = Process.GetProcesses();
            var topProcesses = processes
                .OrderByDescending(p =>
                {
                    try { return p.WorkingSet64; }
                    catch { return 0; }
                })
                .Take(5)
                .Select(p => new ProcessInfo
                {
                    ProcessName = p.ProcessName,
                    ProcessId = p.Id,
                    CpuUsage = 0,
                    MemoryUsage = p.WorkingSet64 / (1024.0 * 1024.0)
                })
                .ToList();

            return new SystemMetrics
            {
                DeviceId = Environment.MachineName,
                Timestamp = DateTime.UtcNow,
                CpuUsage = cpuUsage,
                MemoryUsage = memoryUsage,
                DiskUsage = GetDiskUsage(),
                ProcessCount = processes.Length,
                TopProcesses = topProcesses
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error collecting metrics");
            return new SystemMetrics { DeviceId = Environment.MachineName, Timestamp = DateTime.UtcNow };
        }
    }

    private double GetDiskUsage()
    {
        try
        {
            var driveInfo = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady);
            if (driveInfo != null)
            {
                return (double)(driveInfo.TotalSize - driveInfo.TotalFreeSpace) / driveInfo.TotalSize * 100;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting disk usage");
        }
        return 0;
    }
}

public class CommandExecutor
{
    private readonly ILogger<CommandExecutor> _logger;

    public CommandExecutor()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<CommandExecutor>();
    }

    public async Task<CommandResponse> ExecuteCommandAsync(CommandRequest command)
    {
        var response = new CommandResponse
        {
            CommandId = command.CommandId,
            DeviceId = command.DeviceId,
            Status = CommandStatus.InProgress,
            ExecutedAt = DateTime.UtcNow
        };

        try
        {
            switch (command.Type)
            {
                case CommandType.PowerOff:
                    await ExecutePowerOffAsync();
                    response.Status = CommandStatus.Success;
                    response.Result = "System power off initiated";
                    break;

                case CommandType.Restart:
                    await ExecuteRestartAsync();
                    response.Status = CommandStatus.Success;
                    response.Result = "System restart initiated";
                    break;

                case CommandType.Sleep:
                    ExecuteSleep();
                    response.Status = CommandStatus.Success;
                    response.Result = "System sleep initiated";
                    break;

                case CommandType.LockScreen:
                    ExecuteLockScreen();
                    response.Status = CommandStatus.Success;
                    response.Result = "Screen locked";
                    break;

                case CommandType.KillProcess:
                    KillProcess(command.Parameter);
                    response.Status = CommandStatus.Success;
                    response.Result = $"Process {command.Parameter} terminated";
                    break;

                default:
                    response.Status = CommandStatus.Failed;
                    response.Result = "Unknown command";
                    break;
            }
        }
        catch (Exception ex)
        {
            response.Status = CommandStatus.Failed;
            response.Result = ex.Message;
            _logger.LogError(ex, "Error executing command: {0}", command.Type);
        }

        return response;
    }

    private async Task ExecutePowerOffAsync()
    {
        var psi = new ProcessStartInfo("shutdown.exe", "/s /t 30");
        psi.CreateNoWindow = true;
        using var proc = Process.Start(psi);
        _logger.LogInformation("Power off command executed");
        await Task.Delay(100);
    }

    private async Task ExecuteRestartAsync()
    {
        var psi = new ProcessStartInfo("shutdown.exe", "/r /t 30");
        psi.CreateNoWindow = true;
        using var proc = Process.Start(psi);
        _logger.LogInformation("Restart command executed");
        await Task.Delay(100);
    }

    private void ExecuteSleep()
    {
        var psi = new ProcessStartInfo("rundll32.exe", "powrprof.dll,SetSuspendState 0,1,0");
        psi.CreateNoWindow = true;
        using var proc = Process.Start(psi);
        _logger.LogInformation("Sleep command executed");
    }

    private void ExecuteLockScreen()
    {
        var psi = new ProcessStartInfo("rundll32.exe", "user32.dll,LockWorkStation");
        psi.CreateNoWindow = true;
        using var proc = Process.Start(psi);
        _logger.LogInformation("Lock screen command executed");
    }

    private void KillProcess(string processName)
    {
        try
        {
            var processes = Process.GetProcessesByName(processName);
            foreach (var process in processes)
            {
                process.Kill();
            }
            _logger.LogInformation("Process {0} killed", processName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error killing process");
        }
    }
}
