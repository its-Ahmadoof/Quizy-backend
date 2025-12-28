using Quizzy.Backend.API.Common.Errors;
using System.Globalization;

namespace Quizzy.Backend.API.Common.Localization;

public interface IErrorMessageProvider
{
    (string Title, string Message) GetTexts(string errorCode, string? overrideMessage, string? culture);
}

public class ErrorMessageProvider : IErrorMessageProvider
{
    private static readonly Dictionary<string, (string Title, string Message)> ArabicMessages = new()
    {
        { ApiErrorCodes.ValidationFailed, ("البيانات غير صالحة", "تعذّر قبول بعض الحقول، يرجى مراجعة البيانات المدخلة.") },
        { ApiErrorCodes.BadRequest, ("طلب غير صالح", "البيانات المرسلة غير مكتملة أو غير صحيحة.") },
        { ApiErrorCodes.UnprocessableEntity, ("لا يمكن معالجة الطلب", "تعذّر فهم الطلب بسبب تعارض في البيانات.") },
        { ApiErrorCodes.Unauthorized, ("غير مصرح", "يجب تسجيل الدخول للوصول إلى هذا المحتوى.") },
        { ApiErrorCodes.Forbidden, ("صلاحيات غير كافية", "ليست لديك الصلاحيات الكافية لتنفيذ هذا الإجراء.") },
        { ApiErrorCodes.NotFound, ("العنصر غير موجود", "العنصر المطلوب غير متوفر أو تم حذفه.") },
        { ApiErrorCodes.Conflict, ("تعارض في الطلب", "لا يمكن تنفيذ الطلب بسبب تعارض مع حالة البيانات الحالية.") },
        { ApiErrorCodes.InternalServerError, ("خطأ غير متوقع", "حدث خطأ غير متوقع. يرجى المحاولة لاحقاً.") }
    };

    public (string Title, string Message) GetTexts(string errorCode, string? overrideMessage, string? culture)
    {
        var language = NormalizeLanguage(culture);
        var catalog = ArabicMessages; // Placeholder for future localization support

        if (!catalog.TryGetValue(errorCode, out var entry))
        {
            entry = ArabicMessages[ApiErrorCodes.InternalServerError];
        }

        return string.IsNullOrWhiteSpace(overrideMessage)
            ? entry
            : (entry.Title, overrideMessage);
    }

    private static string NormalizeLanguage(string? culture)
    {
        if (string.IsNullOrWhiteSpace(culture)) return "ar";
        try
        {
            return CultureInfo.CreateSpecificCulture(culture).TwoLetterISOLanguageName.ToLowerInvariant();
        }
        catch
        {
            return "ar";
        }
    }
}
