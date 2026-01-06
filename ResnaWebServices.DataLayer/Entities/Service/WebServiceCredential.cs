using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// نوع اطلاعات دسترسی
/// </summary>
public enum ServiceCredentialType
{
    /// <summary>
    /// نام کاربری
    /// </summary>
    Username = 1,

    /// <summary>
    /// رمز عبور
    /// </summary>
    Password = 2,

    /// <summary>
    /// رمز عبور Root (برای VPS)
    /// </summary>
    RootPassword = 3,

    /// <summary>
    /// آدرس IP
    /// </summary>
    IpAddress = 4,

    /// <summary>
    /// آدرس کنترل پنل
    /// </summary>
    ControlPanelUrl = 5,

    /// <summary>
    /// پورت SSH
    /// </summary>
    SshPort = 6,

    /// <summary>
    /// Nameserver
    /// </summary>
    Nameserver = 7,

    /// <summary>
    /// FTP Host
    /// </summary>
    FtpHost = 8,

    /// <summary>
    /// Database Host
    /// </summary>
    DatabaseHost = 9,

    /// <summary>
    /// سایر
    /// </summary>
    Other = 99
}

/// <summary>
/// اطلاعات دسترسی سرویس (رمزنگاری شده)
/// </summary>
public class WebServiceCredential : BaseEntity
{
    /// <summary>
    /// شناسه سرویس
    /// </summary>
    public int ServiceId { get; set; }

    /// <summary>
    /// نوع اطلاعات
    /// </summary>
    public ServiceCredentialType CredentialType { get; set; }

    /// <summary>
    /// کلید سفارشی (برای نوع Other)
    /// </summary>
    public string? CustomKey { get; set; }

    /// <summary>
    /// برچسب نمایشی
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// مقدار (رمزنگاری شده با AES)
    /// </summary>
    public string? EncryptedValue { get; set; }

    /// <summary>
    /// آیا فقط یکبار قابل مشاهده است؟
    /// </summary>
    public bool IsOneTimeView { get; set; } = false;

    /// <summary>
    /// آیا مشاهده شده است؟
    /// </summary>
    public bool IsViewed { get; set; } = false;

    /// <summary>
    /// تاریخ مشاهده
    /// </summary>
    public DateTime? ViewedDate { get; set; }

    /// <summary>
    /// شناسه کاربر مشاهده کننده
    /// </summary>
    public int? ViewedByUserId { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    #region روابط

    /// <summary>
    /// سرویس مربوطه
    /// </summary>
    public virtual WebService Service { get; set; } = null!;

    /// <summary>
    /// کاربر مشاهده کننده
    /// </summary>
    public virtual User? ViewedByUser { get; set; }

    #endregion
}
