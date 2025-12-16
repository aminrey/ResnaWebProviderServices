namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// وضعیت کاربر
/// </summary>
public enum UserStatus
{
    /// <summary>
    /// فعال
    /// </summary>
    Active = 1,

    /// <summary>
    /// غیرفعال
    /// </summary>
    Inactive = 2,

    /// <summary>
    /// معلق شده
    /// </summary>
    Suspended = 3,

    /// <summary>
    /// حذف شده
    /// </summary>
    Deleted = 4
}
