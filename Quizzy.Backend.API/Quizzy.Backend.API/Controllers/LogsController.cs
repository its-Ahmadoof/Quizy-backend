using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.Core.Interfaces.Logging;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LogsController(IFileLogger fileLogger) : ControllerBase
{
    [HttpGet("download")]
    public async Task<IActionResult> DownloadAsync(CancellationToken cancellationToken)
    {
        try
        {
            var logFile = await fileLogger.GetLogFileAsync(cancellationToken);
            return File(logFile.Content, logFile.ContentType, logFile.FileName);
        }
        catch (Exception ex)
        {
            throw ApiException.Internal("Unable to download the log file.", ex);
        }
    }
}
