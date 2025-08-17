using BrainstormSessions.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace BrainstormSessions.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoggingDemoController : ControllerBase
    {
        private readonly ILoggingDemoService _loggingDemoService;
        private readonly ILogger<LoggingDemoController> _logger;

        public LoggingDemoController(ILoggingDemoService loggingDemoService, ILogger<LoggingDemoController> logger)
        {
            _loggingDemoService = loggingDemoService;
            _logger = logger;
        }

        /// <summary>
        /// Demonstrates all log levels (Trace, Debug, Information, Warning, Error)
        /// GET: api/LoggingDemo/demonstrate
        /// </summary>
        [HttpGet("demonstrate")]
        public async Task<IActionResult> DemonstrateLogging()
        {
            _logger.LogInformation("Logging demonstration endpoint called");
            
            try
            {
                await _loggingDemoService.DemonstrateAllLogLevels();
                return Ok(new { Message = "All log levels demonstrated successfully. Check log files in 'logs' directory." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during logging demonstration");
                return StatusCode(500, new { Message = "Error occurred during demonstration", Error = ex.Message });
            }
        }

        /// <summary>
        /// Simulates a critical error that should trigger email notification
        /// GET: api/LoggingDemo/simulate-error
        /// </summary>
        [HttpGet("simulate-error")]
        public async Task<IActionResult> SimulateError()
        {
            _logger.LogInformation("Error simulation endpoint called");
            
            try
            {
                await _loggingDemoService.SimulateError();
                return Ok(); // This should not be reached
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Simulated error occurred as expected");
                return StatusCode(500, new { 
                    Message = "Simulated error occurred. This should have triggered email notification via SMTP pickup directory.",
                    Error = ex.Message,
                    Note = "Check 'smtp-pickup' directory for email files."
                });
            }
        }

        /// <summary>
        /// Returns information about the logging configuration
        /// GET: api/LoggingDemo/info
        /// </summary>
        [HttpGet("info")]
        public IActionResult GetLoggingInfo()
        {
            _logger.LogInformation("Logging info endpoint called");
            
            return Ok(new
            {
                Message = "BrainstormSessions Logging Configuration",
                LogFiles = new[]
                {
                    "logs/brainstorm-all-*.log - All log levels (Debug and above)",
                    "logs/brainstorm-errors-*.log - Only Error and Critical levels",
                    "logs/brainstorm-info-*.log - Information and Warning levels"
                },
                EmailNotifications = new
                {
                    Directory = "smtp-pickup",
                    TriggerLevel = "Error and Critical",
                    Description = "Email files are created in EML format for SMTP pickup"
                },
                LogLevels = new[]
                {
                    "Trace - Most detailed (not shown in production)",
                    "Debug - Internal system events",
                    "Information - General application flow",
                    "Warning - Unexpected behavior",
                    "Error - Error occurred but application continues",
                    "Critical - Critical errors that should be investigated immediately"
                }
            });
        }
    }
}
