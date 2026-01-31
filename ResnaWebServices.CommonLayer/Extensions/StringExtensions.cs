namespace ResnaWebServices.CommonLayer.Extensions;

/// <summary>
/// توابع کمکی برای رشته‌ها
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// برش رشته به طول مشخص با افزودن سه نقطه
    /// </summary>
    /// <param name="value">رشته ورودی</param>
    /// <param name="maxLength">حداکثر طول</param>
    /// <param name="suffix">پسوند برش (پیش‌فرض: ...)</param>
    /// <returns>رشته برش خورده</returns>
    public static string Truncate(this string? value, int maxLength, string suffix = "...")
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        if (value.Length <= maxLength)
            return value;

        return value[..(maxLength - suffix.Length)] + suffix;
    }

    /// <summary>
    /// تبدیل حجم بایت به فرمت خوانا
    /// </summary>
    /// <param name="bytes">حجم به بایت</param>
    /// <returns>رشته قابل خواندن</returns>
    public static string ToReadableSize(this long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }

    /// <summary>
    /// تبدیل مدت زمان به فرمت خوانا
    /// </summary>
    /// <param name="seconds">ثانیه</param>
    /// <returns>رشته قابل خواندن</returns>
    public static string ToReadableDuration(this long seconds)
    {
        var timeSpan = TimeSpan.FromSeconds(seconds);
        
        if (timeSpan.TotalDays >= 1)
            return $"{(int)timeSpan.TotalDays} روز و {timeSpan.Hours} ساعت";
        
        if (timeSpan.TotalHours >= 1)
            return $"{timeSpan.Hours} ساعت و {timeSpan.Minutes} دقیقه";
        
        if (timeSpan.TotalMinutes >= 1)
            return $"{timeSpan.Minutes} دقیقه و {timeSpan.Seconds} ثانیه";
        
        return $"{timeSpan.Seconds} ثانیه";
    }
}
