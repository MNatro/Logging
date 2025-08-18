using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BrainstormSessions.Api;
using BrainstormSessions.Controllers;
using BrainstormSessions.Core.Interfaces;
using BrainstormSessions.Core.Model;
using Microsoft.Extensions.Logging;
using Moq;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.TestCorrelator;
using Xunit;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace BrainstormSessions.Test.UnitTests
{
    public class LoggingTests : IDisposable
    {
        private readonly ILoggerFactory _loggerFactory;

        public LoggingTests()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.TestCorrelator()
                .CreateLogger();

            _loggerFactory = LoggerFactory.Create(builder =>
                builder.AddSerilog(Log.Logger));
        }

        public void Dispose()
        {
            // TestCorrelator doesn't have a Clear method, disposal happens automatically
            _loggerFactory?.Dispose();
            Log.CloseAndFlush();
        }

        [Fact]
        public async Task HomeController_Index_LogInfoMessages()
        {
            using (TestCorrelator.CreateContext())
            {
                // Arrange
                var mockRepo = new Mock<IBrainstormSessionRepository>();
                mockRepo.Setup(repo => repo.ListAsync())
                    .ReturnsAsync(GetTestSessions());
                var logger = _loggerFactory.CreateLogger<HomeController>();
                var controller = new HomeController(mockRepo.Object, logger);

                // Act
                var result = await controller.Index();

                // Assert
                var logEvents = TestCorrelator.GetLogEventsFromCurrentContext();
                Assert.True(logEvents.Any(l => l.Level == LogEventLevel.Information), 
                    "Expected Info messages in the logs");
            }
        }

        [Fact]
        public async Task HomeController_IndexPost_LogWarningMessage_WhenModelStateIsInvalid()
        {
            using (TestCorrelator.CreateContext())
            {
                // Arrange
                var mockRepo = new Mock<IBrainstormSessionRepository>();
                mockRepo.Setup(repo => repo.ListAsync())
                    .ReturnsAsync(GetTestSessions());
                var logger = _loggerFactory.CreateLogger<HomeController>();
                var controller = new HomeController(mockRepo.Object, logger);
                controller.ModelState.AddModelError("SessionName", "Required");
                var newSession = new HomeController.NewSessionModel();

                // Act
                var result = await controller.Index(newSession);

                // Assert
                var logEvents = TestCorrelator.GetLogEventsFromCurrentContext();
                Assert.True(logEvents.Any(l => l.Level == LogEventLevel.Warning), 
                    "Expected Warn messages in the logs");
            }
        }

        [Fact]
        public async Task IdeasController_CreateActionResult_LogErrorMessage_WhenModelStateIsInvalid()
        {
            using (TestCorrelator.CreateContext())
            {
                // Arrange & Act
                var mockRepo = new Mock<IBrainstormSessionRepository>();
                var logger = _loggerFactory.CreateLogger<IdeasController>();
                var controller = new IdeasController(mockRepo.Object, logger);
                controller.ModelState.AddModelError("error", "some error");

                // Act
                var result = await controller.CreateActionResult(model: null);

                // Assert
                var logEvents = TestCorrelator.GetLogEventsFromCurrentContext();
                Assert.True(logEvents.Any(l => l.Level == LogEventLevel.Error), 
                    "Expected Error messages in the logs");
            }
        }

        [Fact]
        public async Task SessionController_Index_LogDebugMessages()
        {
            using (TestCorrelator.CreateContext())
            {
                // Arrange
                int testSessionId = 1;
                var mockRepo = new Mock<IBrainstormSessionRepository>();
                mockRepo.Setup(repo => repo.GetByIdAsync(testSessionId))
                    .ReturnsAsync(GetTestSessions().FirstOrDefault(
                        s => s.Id == testSessionId));
                var logger = _loggerFactory.CreateLogger<SessionController>();
                var controller = new SessionController(mockRepo.Object, logger);

                // Act
                var result = await controller.Index(testSessionId);

                // Assert
                var logEvents = TestCorrelator.GetLogEventsFromCurrentContext();
                Assert.True(logEvents.Count(l => l.Level == LogEventLevel.Debug) >= 1, 
                    "Expected Debug messages in the logs");
            }
        }

        [Fact]
        public void TestLoggingOutput()
        {
            using (TestCorrelator.CreateContext())
            {
                Log.Information("Test log message");
                
                var logEvents = TestCorrelator.GetLogEventsFromCurrentContext();
                Assert.Single(logEvents);
                Assert.Equal("Test log message", logEvents.First().MessageTemplate.Text);
            }
        }

        private List<BrainstormSession> GetTestSessions()
        {
            var sessions = new List<BrainstormSession>();
            sessions.Add(new BrainstormSession()
            {
                DateCreated = new DateTime(2016, 7, 2),
                Id = 1,
                Name = "Test One"
            });
            sessions.Add(new BrainstormSession()
            {
                DateCreated = new DateTime(2016, 7, 1),
                Id = 2,
                Name = "Test Two"
            });
            return sessions;
        }
    }
}
