using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting;
using System;
using System.IO;
using System.Text;

namespace BrainstormSessions.Logging
{
    public class SmtpPickupDirectorySink : ILogEventSink
    {
        private readonly string _pickupDirectory;
        private readonly ITextFormatter _formatter;
        private readonly LogEventLevel _restrictedToMinimumLevel;
        private readonly string _fromEmail;
        private readonly string _toEmail;
        private readonly string _subject;

        public SmtpPickupDirectorySink(
            string pickupDirectory,
            ITextFormatter formatter,
            LogEventLevel restrictedToMinimumLevel,
            string fromEmail,
            string toEmail,
            string subject)
        {
            _pickupDirectory = pickupDirectory ?? throw new ArgumentNullException(nameof(pickupDirectory));
            _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
            _restrictedToMinimumLevel = restrictedToMinimumLevel;
            _fromEmail = fromEmail ?? throw new ArgumentNullException(nameof(fromEmail));
            _toEmail = toEmail ?? throw new ArgumentNullException(nameof(toEmail));
            _subject = subject ?? throw new ArgumentNullException(nameof(subject));

            // Ensure pickup directory exists
            Directory.CreateDirectory(_pickupDirectory);
        }

        public void Emit(LogEvent logEvent)
        {
            if (logEvent.Level < _restrictedToMinimumLevel)
                return;

            try
            {
                var fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid():N}.eml";
                var filePath = Path.Combine(_pickupDirectory, fileName);

                using var writer = new StringWriter();
                _formatter.Format(logEvent, writer);
                var logMessage = writer.ToString();

                var emailContent = CreateEmailContent(logMessage, logEvent);

                File.WriteAllText(filePath, emailContent, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                // Log to console if email logging fails
                Console.WriteLine($"Failed to write log email to pickup directory: {ex.Message}");
            }
        }

        private string CreateEmailContent(string logMessage, LogEvent logEvent)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"To: {_toEmail}");
            sb.AppendLine($"From: {_fromEmail}");
            sb.AppendLine($"Subject: {_subject} - {logEvent.Level}");
            sb.AppendLine("Content-Type: text/plain; charset=utf-8");
            sb.AppendLine();
            sb.AppendLine($"Log Level: {logEvent.Level}");
            sb.AppendLine($"Timestamp: {logEvent.Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}");
            if (logEvent.Exception != null)
            {
                sb.AppendLine($"Exception: {logEvent.Exception.GetType().Name}");
                sb.AppendLine($"Message: {logEvent.Exception.Message}");
                sb.AppendLine($"Stack Trace: {logEvent.Exception.StackTrace}");
            }
            sb.AppendLine();
            sb.AppendLine("Log Message:");
            sb.AppendLine(logMessage);

            return sb.ToString();
        }
    }
}
