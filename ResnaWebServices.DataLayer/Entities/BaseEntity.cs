namespace ResnaWebServices.CommonLayer.Entities;

/// <summary>
/// کلاس پایه برای تمام Entity ها
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// شناسه یکتا
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// تاریخ ایجاد
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>
    /// تاریخ آخرین ویرایش
    /// </summary>
    public DateTime? ModifiedDate { get; set; }

    /// <summary>
    /// آیا حذف شده است؟
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// تاریخ حذف
    /// </summary>
    public DateTime? DeletedDate { get; set; }
}
