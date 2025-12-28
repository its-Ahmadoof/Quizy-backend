namespace Quizzy.Backend.Service.Validation.Localization;

public static class ValidationMessages
{
    public static string Required(string field) => $"حقل {field} مطلوب.";
    public static string Invalid(string field) => $"{field} غير صالح.";
    public static string MinLength(string field, int length) => $"{field} يجب ألا يقل عن {length} أحرف.";
    public static string MaxLength(string field, int length) => $"{field} يجب ألا يتجاوز {length} حرفاً.";
    public static string ListNotEmpty(string field) => $"يجب تحديد {field} واحد على الأقل.";
    public static string NotFound(string field) => $"{field} غير موجود.";
    public static string MustBePositive(string field) => $"{field} يجب أن يكون أكبر من الصفر.";
    public static string MustBeBetween(string field, int min, int max) => $"{field} يجب أن يكون بين {min} و {max}.";
}
