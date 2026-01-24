using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities.Ticketing;

/// <summary>
/// دسته‌بندی تیکت‌ها
/// مثل: فنی، مالی، فروش، پشتیبانی عمومی
/// </summary>
public class WebTicketCategory : BaseEntity
{
    /// <summary>
    /// نام فارسی
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// نام انگلیسی
    /// </summary>
    public string? NameEn { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// کلاس آیکون (FontAwesome)
    /// </summary>
    public string? IconClass { get; set; }

    /// <summary>
    /// کلاس رنگ
    /// </summary>
    public string? ColorClass { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// شناسه دسته‌بندی والد (برای سلسله‌مراتب)
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// بخش پیش‌فرض برای ارجاع تیکت‌های این دسته
    /// از OrderApprovalSteps استفاده می‌شود
    /// </summary>
    public int? DefaultDepartment { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    #region روابط

    /// <summary>
    /// دسته‌بندی والد
    /// </summary>
    public virtual WebTicketCategory? Parent { get; set; }

    /// <summary>
    /// زیردسته‌ها
    /// </summary>
    public virtual ICollection<WebTicketCategory> Children { get; set; } = new List<WebTicketCategory>();

    /// <summary>
    /// تیکت‌های این دسته
    /// </summary>
    public virtual ICollection<WebTicket> Tickets { get; set; } = new List<WebTicket>();

    #endregion
}
