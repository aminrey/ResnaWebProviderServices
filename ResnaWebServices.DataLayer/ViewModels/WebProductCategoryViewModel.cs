using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ویومدل دسته‌بندی محصول
/// </summary>
public class WebProductCategoryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public string? ParentName { get; set; }
    public string? Description { get; set; }
    public string? DescriptionEn { get; set; }
    public string? ImagePath { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public int ProductCount { get; set; }
    public int ChildCount { get; set; }
    public List<WebProductCategoryViewModel> Children { get; set; } = new();
}

/// <summary>
/// ویومدل انتخاب دسته‌بندی (برای Dropdown)
/// </summary>
public class CategorySelectViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public int Level { get; set; }
    public string DisplayName => new string('─', Level * 2) + (Level > 0 ? " " : "") + Name;
}

/// <summary>
/// DTO ایجاد دسته‌بندی محصول
/// </summary>
public class CreateProductCategoryDto
{
    [Required(ErrorMessage = "نام فارسی الزامی است")]
    [MaxLength(200, ErrorMessage = "نام فارسی نمی‌تواند بیشتر از 200 کاراکتر باشد")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "نام انگلیسی الزامی است")]
    [MaxLength(200, ErrorMessage = "نام انگلیسی نمی‌تواند بیشتر از 200 کاراکتر باشد")]
    public required string NameEn { get; set; }

    [Required(ErrorMessage = "Slug الزامی است")]
    [MaxLength(200, ErrorMessage = "Slug نمی‌تواند بیشتر از 200 کاراکتر باشد")]
    [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug فقط می‌تواند شامل حروف کوچک انگلیسی، اعداد و خط تیره باشد")]
    public required string Slug { get; set; }

    public int? ParentId { get; set; }

    [MaxLength(500, ErrorMessage = "توضیحات فارسی نمی‌تواند بیشتر از 500 کاراکتر باشد")]
    public string? Description { get; set; }

    [MaxLength(500, ErrorMessage = "توضیحات انگلیسی نمی‌تواند بیشتر از 500 کاراکتر باشد")]
    public string? DescriptionEn { get; set; }

    public string? ImagePath { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO ویرایش دسته‌بندی محصول
/// </summary>
public class UpdateProductCategoryDto : CreateProductCategoryDto
{
    public int Id { get; set; }
}
