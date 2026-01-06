using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// اطلاعات احراز هویت CloudProvider (رمزنگاری شده با AES)
/// </summary>
public class WebCloudProviderCredential : BaseEntity
{
    /// <summary>
    /// شناسه CloudProvider
    /// </summary>
    public int CloudProviderId { get; set; }

    /// <summary>
    /// نام کاربری (رمزنگاری شده)
    /// </summary>
    public string? EncryptedUsername { get; set; }

    /// <summary>
    /// رمز عبور (رمزنگاری شده)
    /// </summary>
    public string? EncryptedPassword { get; set; }

    /// <summary>
    /// توکن API (رمزنگاری شده)
    /// </summary>
    public string? EncryptedApiToken { get; set; }

    /// <summary>
    /// کلید API (رمزنگاری شده)
    /// </summary>
    public string? EncryptedApiKey { get; set; }

    /// <summary>
    /// Secret Key (رمزنگاری شده)
    /// </summary>
    public string? EncryptedSecretKey { get; set; }

    /// <summary>
    /// اطلاعات اضافی (JSON رمزنگاری شده)
    /// </summary>
    public string? EncryptedExtraData { get; set; }

    /// <summary>
    /// آخرین تاریخ تغییر اطلاعات
    /// </summary>
    public DateTime? LastChangedDate { get; set; }

    /// <summary>
    /// شناسه کاربر تغییر دهنده
    /// </summary>
    public int? LastChangedByUserId { get; set; }

    #region روابط

    /// <summary>
    /// CloudProvider مربوطه
    /// </summary>
    public virtual WebCloudProvider CloudProvider { get; set; } = null!;

    /// <summary>
    /// کاربر تغییر دهنده
    /// </summary>
    public virtual User? LastChangedByUser { get; set; }

    #endregion
}
