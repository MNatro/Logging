using Serilog;
using Serilog.Configuration;
using Serilog.Events;
using Serilog.Formatting.Display;
using System;

namespace BrainstormSessions.Logging
{
    public static class SmtpPickupDirectorySinkExtensions
    {
        public static LoggerConfiguration SmtpPickupDirectory(
            this LoggerSinkConfiguration loggerConfiguration,
            string pickupDirectory,
            string fromEmail,
            string toEmail,
            string subject = "Application Log",
            LogEventLevel restrictedToMinimumLevel = LogEventLevel.Information,
            string outputTemplate = "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
        {
            if (loggerConfiguration == null) throw new ArgumentNullException(nameof(loggerConfiguration));
            
            var formatter = new MessageTemplateTextFormatter(outputTemplate);
            
            return loggerConfiguration.Sink(
                new SmtpPickupDirectorySink(
                    pickupDirectory,
                    formatter,
                    restrictedToMinimumLevel,
                    fromEmail,
                    toEmail,
                    subject));
        }
    }
}
