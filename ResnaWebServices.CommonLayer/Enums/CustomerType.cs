namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// نوع کاربر
/// </summary>
public enum CustomerType : byte
{
    /// <summary>
    /// کاربر سیستم (Admin, Manager)
    /// </summary>
    SystemUser = 1,

    /// <summary>
    /// مشتری
    /// </summary>
    Customer = 2
}
