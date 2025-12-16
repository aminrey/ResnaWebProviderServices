using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO حذف لاگ‌های قدیمی
/// </summary>
public class DeleteOldLogsDto
{
    /// <summary>
    /// حذف بر اساس تاریخ
    /// </summary>
    [Display(Name = "حذف قدیمی‌تر از تاریخ")]
    public DateTime? OlderThanDate { get; set; }

    /// <summary>
    /// نگه‌داشتن تعداد مشخص
    /// </summary>
    [Display(Name = "نگه‌داشتن آخرین")]
    [Range(100, 1000000, ErrorMessage = "تعداد باید بین 100 تا 1,000,000 باشد")]
    public int? KeepCount { get; set; }
}
