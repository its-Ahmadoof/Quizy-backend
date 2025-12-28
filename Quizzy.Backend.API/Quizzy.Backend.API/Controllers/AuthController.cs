using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.Service.AuthServices.Dtos;
using Quizzy.Backend.Service.AuthServices.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthDto>> RegisterAsync([FromBody] RegisterDto model, CancellationToken ct)
    {
        var result = await authService.RegisterAsync(model, ct);

        if (!result.IsAuthenticated && !result.RequiresVerification)
        {
            throw ApiException.BadRequest("تعذر إنشاء الحساب. يرجى التحقق من البيانات وإعادة المحاولة.");
        }

        result.Message = "تم إرسال رمز التفعيل عبر واتساب.";
        return Ok(result);
    }

    [HttpPost("register/verify")]
    public async Task<ActionResult<AuthDto>> VerifyOtpAsync([FromBody] VerifyOtpDto model, CancellationToken ct)
    {
        var result = await authService.VerifyOtpAsync(model, ct);

        if (!result.IsAuthenticated)
        {
            throw ApiException.BadRequest("رمز التحقق غير صالح أو منتهي.");
        }

        result.Message = "تم تفعيل الحساب بنجاح.";
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthDto>> LogInAsync([FromBody] LogInDto model, CancellationToken ct)
    {
        var result = await authService.LogInAsync(model, ct);

        if (!result.IsAuthenticated)
        {
            throw ApiException.Unauthorized("بيانات تسجيل الدخول غير صحيحة.");
        }

        result.Message = "تم تسجيل الدخول بنجاح.";
        return Ok(result);
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfileAsync([FromBody] UpdateProfileDto model, CancellationToken ct)
    {
        var userId = GetUserIdFromClaims(User);
        if (userId is null)
        {
            throw ApiException.Unauthorized("يرجى تسجيل الدخول أولاً.");
        }

        var result = await authService.UpdateProfileAsync(userId.Value, model, ct);
        var payload = result.EnsureValue(() => ApiException.BadRequest("تعذر تحديث الملف الشخصي."));

        return Ok(payload);
    }

    [AllowAnonymous]
    [HttpPost("password/forgot")]
    public async Task<IActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordRequestDto model, CancellationToken ct)
    {
        var resetResult = await authService.RequestPasswordResetAsync(model, ct);
        resetResult.EnsureValue(() => ApiException.BadRequest("تعذر إرسال رمز الاستعادة."));

        return Ok(new { message = "تم إرسال رمز الاستعادة عبر واتساب." });
    }

    [AllowAnonymous]
    [HttpPost("password/reset")]
    public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordDto model, CancellationToken ct)
    {
        var resetResult = await authService.ResetPasswordAsync(model, ct);
        resetResult.EnsureValue(() => ApiException.BadRequest("تعذر إعادة تعيين كلمة المرور."));

        return Ok(new { message = "تم إعادة تعيين كلمة المرور بنجاح." });
    }

    [Authorize]
    [HttpPost("password/change")]
    public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordDto model, CancellationToken ct)
    {
        var userId = GetUserIdFromClaims(User);
        if (userId is null)
        {
            throw ApiException.Unauthorized("يرجى تسجيل الدخول أولاً.");
        }

        var changeResult = await authService.ChangePasswordAsync(userId.Value, model, ct);
        changeResult.EnsureValue(() => ApiException.BadRequest("تعذر تغيير كلمة المرور."));

        return Ok(new { message = "تم تغيير كلمة المرور بنجاح." });
    }

    [Authorize]
    [HttpGet("current-user")]
    public async Task<IActionResult> CurrentUserAsync(CancellationToken ct)
    {
        var userId = GetUserIdFromClaims(User);
        if (userId is null)
        {
            throw ApiException.Unauthorized("يرجى تسجيل الدخول أولاً.");
        }

        var result = await authService.GetCurrentUserAsync(userId.Value, ct);
        var user = result.EnsureValue(() => ApiException.NotFound("المستخدم غير موجود."));

        return Ok(user);
    }

    private static Guid? GetUserIdFromClaims(ClaimsPrincipal principal)
    {
        var idValue = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                     ?? principal.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? principal.FindFirstValue(ClaimTypes.Name);

        return Guid.TryParse(idValue, out var userId) ? userId : null;
    }
}
