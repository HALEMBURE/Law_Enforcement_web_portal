namespace LawEnforcementWebPortal.Services;

public interface ILoggingService
{
    void LogInformation(string message, params object?[] args);
    void LogWarning(string message, params object?[] args);
    void LogError(string message, Exception? ex = null, params object?[] args);
    void LogDebug(string message, params object?[] args);
}

public class LoggingService : ILoggingService
{
    private readonly ILogger<LoggingService> _logger;

    public LoggingService(ILogger<LoggingService> logger)
    {
        _logger = logger;
    }

    public void LogInformation(string message, params object?[] args)
    {
        _logger.LogInformation(message, args);
    }

    public void LogWarning(string message, params object?[] args)
    {
        _logger.LogWarning(message, args);
    }

    public void LogError(string message, Exception? ex = null, params object?[] args)
    {
        _logger.LogError(ex, message, args);
    }

    public void LogDebug(string message, params object?[] args)
    {
        _logger.LogDebug(message, args);
    }
}
