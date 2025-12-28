using System.Text;
using System.Threading;
using Microsoft.Extensions.Hosting;
using Quizzy.Backend.Core.Interfaces.Logging;

namespace Quizzy.Backend.Infrastructure.Logging;

public class FileLogger(IHostEnvironment environment) : IFileLogger
{
    private const string StorageFolder = "Storage";
    private const string LogsFolder = "Logs";
    private const string DefaultFileName = "app-logs.txt";
    private const string DefaultContentType = "text/plain";

    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private readonly string _logDirectory = Path.Combine(environment.ContentRootPath, StorageFolder, LogsFolder);
    private readonly string _logFilePath = Path.Combine(environment.ContentRootPath, StorageFolder, LogsFolder, DefaultFileName);

    public async Task LogAsync(string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        await EnsureLogFileExistsAsync(cancellationToken);

        var entry = $"{DateTimeOffset.UtcNow:O}\t{message}";

        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            Directory.CreateDirectory(_logDirectory);
            await using var stream = new FileStream(
                _logFilePath,
                FileMode.Append,
                FileAccess.Write,
                FileShare.Read,
                bufferSize: 4096,
                options: FileOptions.Asynchronous | FileOptions.WriteThrough);

            await using var writer = new StreamWriter(stream, Encoding.UTF8);
            await writer.WriteAsync(entry.AsMemory(), cancellationToken);
            await writer.WriteAsync(Environment.NewLine.AsMemory(), cancellationToken);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Unable to write to the log file.", ex);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task<LogFileDescriptor> GetLogFileAsync(CancellationToken cancellationToken = default)
    {
        await EnsureLogFileExistsAsync(cancellationToken);

        try
        {
            var stream = new FileStream(
                _logFilePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite,
                bufferSize: 4096,
                options: FileOptions.Asynchronous | FileOptions.SequentialScan);

            return new LogFileDescriptor(stream, DefaultContentType, Path.GetFileName(_logFilePath));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Unable to read the log file.", ex);
        }
    }

    private async Task EnsureLogFileExistsAsync(CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(_logDirectory);

        if (File.Exists(_logFilePath))
        {
            return;
        }

        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            if (File.Exists(_logFilePath))
            {
                return;
            }

            await using var stream = new FileStream(
                _logFilePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.Read,
                bufferSize: 4096,
                options: FileOptions.Asynchronous);
            await using var writer = new StreamWriter(stream, Encoding.UTF8);
            await writer.WriteAsync("# Log file initialized".AsMemory(), cancellationToken);
            await writer.WriteAsync(Environment.NewLine.AsMemory(), cancellationToken);
        }
        finally
        {
            _writeLock.Release();
        }
    }
}
