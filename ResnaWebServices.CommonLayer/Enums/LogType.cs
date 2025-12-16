namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// انواع عملیات لاگ
/// </summary>
public enum LogType
{
    /// <summary>
    /// ورود به سیستم
    /// </summary>
    Login = 1,

    /// <summary>
    /// خروج از سیستم
    /// </summary>
    Logout = 2,

    /// <summary>
    /// ایجاد رکورد جدید
    /// </summary>
    Create = 3,

    /// <summary>
    /// ویرایش رکورد
    /// </summary>
    Update = 4,

    /// <summary>
    /// حذف رکورد
    /// </summary>
    Delete = 5,

    /// <summary>
    /// مشاهده صفحه
    /// </summary>
    View = 6,

    /// <summary>
    /// خطا
    /// </summary>
    Error = 7,

    /// <summary>
    /// تلاش ناموفق لاگین
    /// </summary>
    SecurityFailed = 8,

    /// <summary>
    /// تخصیص نقش
    /// </summary>
    AssignRole = 9,

    /// <summary>
    /// تغییر رمز عبور
    /// </summary>
    ChangePassword = 10
}
