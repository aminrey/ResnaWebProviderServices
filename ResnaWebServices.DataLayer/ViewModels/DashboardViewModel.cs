namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel برای داشبورد مدیریت
/// </summary>
public class DashboardViewModel
{
    /// <summary>
    /// تعداد کل کاربران
    /// </summary>
    public int TotalUsers { get; set; }

    /// <summary>
    /// تعداد کاربران فعال
    /// </summary>
    public int ActiveUsers { get; set; }

    /// <summary>
    /// تعداد کاربران آنلاین
    /// </summary>
    public int OnlineUsers { get; set; }

    /// <summary>
    /// تعداد کل نقش‌ها
    /// </summary>
    public int TotalRoles { get; set; }

    /// <summary>
    /// آخرین کاربران ثبت‌نام شده
    /// </summary>
    public List<UserViewModel> RecentUsers { get; set; } = [];

    /// <summary>
    /// آمار ورود کاربران در 7 روز گذشته
    /// </summary>
    public Dictionary<string, int> LoginStats { get; set; } = [];
}
