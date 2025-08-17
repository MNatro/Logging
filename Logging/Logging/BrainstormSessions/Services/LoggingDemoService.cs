using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace BrainstormSessions.Services
{
    public interface ILoggingDemoService
    {
        Task DemonstrateAllLogLevels();
        Task SimulateError();
    }

    public class LoggingDemoService : ILoggingDemoService
    {
        private readonly ILogger<LoggingDemoService> _logger;

        public LoggingDemoService(ILogger<LoggingDemoService> logger)
        {
            _logger = logger;
        }

        public async Task DemonstrateAllLogLevels()
        {
            _logger.LogTrace("This is a TRACE level message - very detailed diagnostic information");
            
            _logger.LogDebug("This is a DEBUG level message - internal system events");
            
            _logger.LogInformation("This is an INFORMATION level message - general application flow");
            
            _logger.LogWarning("This is a WARNING level message - unexpected behavior that doesn't prevent the application from working");
            
            try
            {
                // Simulate a potential issue
                await Task.Delay(1);
                throw new InvalidOperationException("This is a simulated exception for demonstration");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "This is an ERROR level message - error occurred but application can continue");
            }
            
            _logger.LogInformation("Log level demonstration completed successfully");
        }

        public async Task SimulateError()
        {
            _logger.LogInformation("Simulating a critical error scenario");
            
            try
            {
                await Task.Delay(10);
                throw new Exception("This is a simulated critical error that should trigger email notification");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "CRITICAL ERROR: This should trigger email notification via SMTP pickup directory");
                throw; // Re-throw to demonstrate error handling
            }
        }
    }
}
