using System.Collections.Concurrent;
using System.Text;
using Microsoft.Extensions.Logging;
using Quizzy.Backend.Core.Interfaces.Logging;

namespace Quizzy.Backend.API.Logging;

/// <summary>
/// ILoggerProvider adapter that forwards logs to the shared async file logger.
/// </summary>
public class FileLoggerProvider : ILoggerProvider
{
    private readonly IFileLogger _fileLogger;
    private readonly LogLevel _minLevel;
    private readonly ConcurrentDictionary<string, FileLogger> _loggers = new();

    public FileLoggerProvider(IFileLogger fileLogger, LogLevel minLevel = LogLevel.Information)
    {
        _fileLogger = fileLogger;
        _minLevel = minLevel;
    }

    public ILogger CreateLogger(string categoryName) =>
        _loggers.GetOrAdd(categoryName, name => new FileLogger(name, _fileLogger, _minLevel));

    public void Dispose() => _loggers.Clear();

    private sealed class FileLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly IFileLogger _fileLogger;
        private readonly LogLevel _minLevel;

        public FileLogger(string categoryName, IFileLogger fileLogger, LogLevel minLevel)
        {
            _categoryName = categoryName;
            _fileLogger = fileLogger;
            _minLevel = minLevel;
        }

        public IDisposable BeginScope<TState>(TState state) => NullScope.Instance;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= _minLevel;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var message = formatter(state, exception);
            var sb = new StringBuilder();
            sb.Append(DateTime.UtcNow.ToString("o"));
            sb.Append(" [").Append(logLevel).Append("] ");
            sb.Append(_categoryName).Append(": ");
            sb.Append(message);
            if (exception != null)
            {
                sb.Append(" | ").Append(exception);
            }

            try
            {
                _fileLogger.LogAsync(sb.ToString()).GetAwaiter().GetResult();
            }
            catch
            {
                // Avoid throwing from the logging pipeline
            }
        }
    }

    private sealed class NullScope : IDisposable
    {
        public static NullScope Instance { get; } = new NullScope();
        public void Dispose() { }
    }
}
