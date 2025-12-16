using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت رابطه کاربر و نقش (Many-to-Many)
/// </summary>
public class UserRole : BaseEntity
{
    /// <summary>
    /// شناسه کاربر
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// کاربر
    /// </summary>
    public virtual User User { get; set; } = null!;

    /// <summary>
    /// شناسه نقش
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// نقش
    /// </summary>
    public virtual Role Role { get; set; } = null!;
}
