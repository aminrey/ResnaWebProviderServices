namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای به‌روزرسانی ترتیب نمایش (Drag & Drop)
/// </summary>
public class UpdateDisplayOrderDto
{
    /// <summary>
    /// شناسه آیتم
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ترتیب جدید
    /// </summary>
    public int DisplayOrder { get; set; }
}
