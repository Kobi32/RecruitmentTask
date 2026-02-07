using Microsoft.Extensions.Configuration;
using Recruitment_Task.Interfaces;

namespace Recruitment_Task.Logging;

public class ConsoleLogger : ILogger
{
    private readonly LogLevel _logLevel;
    public ConsoleLogger(IConfiguration config)
    {
        var logLevelString = config["LogLevel"] ?? "Info";
        _logLevel = Enum.Parse<LogLevel>(logLevelString, ignoreCase: true);
    }
    public void LogInfo(string message)
    {
        if (_logLevel == LogLevel.Error)
        {
            return;
        }
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} [INFO]: {message}");
    }
    public void LogError(string message, Exception ex)
    {
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} [ERROR]: {message} - Exception: {ex.Message}");
    }
}
