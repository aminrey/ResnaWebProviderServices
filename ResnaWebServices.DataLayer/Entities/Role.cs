using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت نقش
/// </summary>
public class Role : BaseEntity
{
    /// <summary>
    /// نام نقش
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام نمایشی نقش
    /// </summary>
    public required string DisplayName { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// آیا نقش سیستمی است؟
    /// </summary>
    public bool IsSystemRole { get; set; } = false;

    /// <summary>
    /// کاربران دارای این نقش
    /// </summary>
    public virtual ICollection<UserRole> UserRoles { get; set; } = [];
}
