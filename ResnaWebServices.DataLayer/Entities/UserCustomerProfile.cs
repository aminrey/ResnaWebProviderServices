using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// اطلاعات تکمیلی مشتری
/// </summary>
public class UserCustomerProfile : BaseEntity
{
    /// <summary>
    /// شناسه کاربر (Foreign Key)
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// کد ملی / شماره ملی
    /// </summary>
    public string? NationalCode { get; set; }

    /// <summary>
    /// آدرس کامل
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// شهر
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// استان
    /// </summary>
    public string? Province { get; set; }

    /// <summary>
    /// کد پستی
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// تاریخ تولد
    /// </summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>
    /// نام شرکت / سازمان (اختیاری)
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// شماره ثبت شرکت (اختیاری)
    /// </summary>
    public string? CompanyRegistrationNumber { get; set; }

    /// <summary>
    /// شماره اقتصادی (اختیاری)
    /// </summary>
    public string? EconomicCode { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// رابطه با جدول کاربران
    /// </summary>
    public virtual User User { get; set; } = null!;
}
