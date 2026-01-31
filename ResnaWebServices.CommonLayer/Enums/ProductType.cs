namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// نوع محصول پایه - مشخص‌کننده دسته‌بندی اصلی محصول
/// </summary>
public enum ProductType
{
    /// <summary>
    /// هاست اشتراکی
    /// </summary>
    Hosting = 1,

    /// <summary>
    /// سرور اختصاصی
    /// </summary>
    DedicatedServer = 2,

    /// <summary>
    /// سرور مجازی (VPS)
    /// </summary>
    VirtualServer = 3,

    /// <summary>
    /// دامین (دامنه)
    /// </summary>
    Domain = 4,

    /// <summary>
    /// شبکه توزیع محتوا (CDN)
    /// </summary>
    CDN = 5,

    /// <summary>
    /// گواهی امنیتی SSL
    /// </summary>
    SSL = 6,

    /// <summary>
    /// خدمات ابری
    /// </summary>
    CloudServices = 7,

    /// <summary>
    /// آنتی ویروس
    /// </summary>
    Antivirus = 8,

    /// <summary>
    /// VPN
    /// </summary>
    VPN = 9,

    /// <summary>
    /// لایسنس نرم‌افزار
    /// </summary>
    License = 10,

    /// <summary>
    /// متفرقه - محصولات بدون نیاز به تعریف اولیه
    /// </summary>
    Miscellaneous = 11
}
