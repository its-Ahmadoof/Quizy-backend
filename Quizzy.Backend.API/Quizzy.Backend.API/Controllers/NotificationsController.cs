using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Notifications.Requests;
using Quizzy.Backend.Service.DTOs.Notifications.Responses;
using Quizzy.Backend.Service.IServices;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Quizzy.Backend.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    [HttpPost("push")]
    public async Task<IActionResult> PushAsync(
        [FromBody] PushNotificationRequestDto request,
        CancellationToken ct)
    {
        var actorId = GetUserIdFromClaims(User);
        var result = await notificationService.SendAsync(request, actorId, ct);

        var notification = result.EnsureValue(() => ApiException.BadRequest("تعذر إرسال الإشعار."));
        return Ok(notification);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<NotificationDto>>> GetAsync(
        [FromQuery] PaginationParameter pagination,
        CancellationToken ct = default)
    {
        var result = await notificationService.GetAsync(pagination, ct);
        var payload = result.EnsureValue(() => ApiException.Internal("تعذر جلب الإشعارات."));

        return Ok(payload);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<PagedResult<NotificationDto>>> GetForUserAsync(
        Guid userId,
        [FromQuery] PaginationParameter pagination,
        CancellationToken ct = default)
    {
        var result = await notificationService.GetForUserAsync(userId, pagination, ct);
        var payload = result.EnsureValue(() => ApiException.Internal("تعذر جلب الإشعارات."));

        return Ok(payload);
    }

    [HttpGet("me")]
    public async Task<ActionResult<PagedResult<NotificationDto>>> GetForCurrentUserAsync(
        [FromQuery] PaginationParameter pagination,
        CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims(User);
        if (userId is null)
        {
            throw ApiException.Unauthorized("يرجى تسجيل الدخول أولاً.");
        }

        var result = await notificationService.GetForUserAsync(userId.Value, pagination, ct);
        var payload = result.EnsureValue(() => ApiException.Internal("تعذر جلب الإشعارات."));

        return Ok(payload);
    }

    [HttpPost("devices")]
    public async Task<ActionResult<PagedResult<NotificationDto>>> RegisterDeviceAsync(
        [FromBody] RegisterDeviceRequestDto request,
        CancellationToken ct)
    {
        var userId = GetUserIdFromClaims(User);
        if (userId.HasValue && request.UserId != Guid.Empty && request.UserId != userId.Value)
        {
            throw new ForbiddenException("لا يمكنك ربط جهاز بمستخدم آخر.");
        }

        if (userId.HasValue && request.UserId == Guid.Empty)
        {
            request.UserId = userId.Value;
        }

        var result = await notificationService.RegisterDeviceAsync(request, ct);
        var device = result.EnsureValue(() => ApiException.BadRequest("تعذر تسجيل الجهاز للإشعارات."));

        return Ok(device);
    }

    [HttpDelete("devices")]
    public async Task<IActionResult> UnregisterDeviceAsync(
        [FromBody] UnregisterDeviceRequestDto request,
        CancellationToken ct)
    {
        var userId = GetUserIdFromClaims(User);
        if (userId.HasValue && request.UserId != Guid.Empty && request.UserId != userId.Value)
        {
            throw new ForbiddenException("لا يمكنك إلغاء تسجيل جهاز لمستخدم آخر.");
        }

        if (!userId.HasValue && request.UserId == Guid.Empty)
        {
            throw ApiException.BadRequest("يجب تحديد المستخدم الذي سيتم إزالة جهازه.");
        }

        if (userId.HasValue)
        {
            request.UserId = userId.Value;
        }

        var result = await notificationService.UnregisterDeviceAsync(request, ct);
        result.EnsureValue(() => ApiException.BadRequest("تعذر إلغاء تسجيل الجهاز."));

        return Ok(new { removed = true });
    }

    [HttpGet("devices")]
    public async Task<IActionResult> GetDevicesAsync(CancellationToken ct)
    {
        var userId = GetUserIdFromClaims(User);
        if (userId is null)
        {
            throw ApiException.Unauthorized("يرجى تسجيل الدخول أولاً.");
        }

        var result = await notificationService.GetDevicesAsync(userId.Value, ct);
        var devices = result.EnsureValue(() => ApiException.Internal("تعذر جلب الأجهزة المسجلة."));

        return Ok(devices);
    }

    private static Guid? GetUserIdFromClaims(ClaimsPrincipal principal)
    {
        var idValue = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                     ?? principal.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? principal.FindFirstValue(ClaimTypes.Name);

        return Guid.TryParse(idValue, out var userId) ? userId : null;
    }
}
