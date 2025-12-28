using System.Threading;

namespace Quizzy.Backend.Core.Interfaces.Logging;

public sealed record LogFileDescriptor(Stream Content, string ContentType, string FileName);

public interface IFileLogger
{
    Task LogAsync(string message, CancellationToken cancellationToken = default);

    Task<LogFileDescriptor> GetLogFileAsync(CancellationToken cancellationToken = default);
}
