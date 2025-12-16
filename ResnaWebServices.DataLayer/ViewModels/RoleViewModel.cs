namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel برای نمایش نقش
/// </summary>
public class RoleViewModel
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string DisplayName { get; set; }
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// تعداد کاربران دارای این نقش
    /// </summary>
    public int UsersCount { get; set; }
}
