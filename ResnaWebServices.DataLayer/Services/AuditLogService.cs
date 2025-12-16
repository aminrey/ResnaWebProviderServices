using System.Text.Json;
using Microsoft.AspNetCore.Http;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// سرویس مدیریت لاگ‌های سیستم
/// </summary>
public class AuditLogService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// ثبت لاگ به صورت async
    /// </summary>
    public async Task LogAsync(
        LogType logType,
        string? description = null,
        string? entityName = null,
        int? entityId = null,
        object? oldValues = null,
        object? newValues = null,
        LogLevel logLevel = LogLevel.Information,
        string? errorDetails = null)
    {
        try
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var userId = GetCurrentUserId();
            var username = GetCurrentUsername();

            var log = new AuditLog
            {
                UserId = userId,
                Username = username,
                LogType = logType,
                LogLevel = logLevel,
                EntityName = entityName,
                EntityId = entityId,
                OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
                IpAddress = httpContext?.Connection.RemoteIpAddress?.ToString(),
                UserAgent = httpContext?.Request.Headers["User-Agent"].ToString(),
                RequestUrl = httpContext != null ? $"{httpContext.Request.Scheme}://{httpContext.Request.Host}{httpContext.Request.Path}{httpContext.Request.QueryString}" : null,
                HttpMethod = httpContext?.Request.Method,
                Description = description,
                ErrorDetails = errorDetails,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.AuditLogs.AddAsync(log);
            await _unitOfWork.SaveChangesAsync();
        }
        catch
        {
            // در صورت خطا در لاگینگ، سیستم را متوقف نکنیم
        }
    }

    /// <summary>
    /// ثبت لاگ ورود
    /// </summary>
    public async Task LogLoginAsync(string username, bool isSuccessful)
    {
        await LogAsync(
            isSuccessful ? LogType.Login : LogType.SecurityFailed,
            isSuccessful ? $"ورود موفق: {username}" : $"تلاش ناموفق ورود: {username}",
            logLevel: isSuccessful ? LogLevel.Information : LogLevel.Warning
        );
    }

    /// <summary>
    /// ثبت لاگ خروج
    /// </summary>
    public async Task LogLogoutAsync(string username)
    {
        await LogAsync(
            LogType.Logout,
            $"خروج از سیستم: {username}"
        );
    }

    /// <summary>
    /// ثبت لاگ ایجاد
    /// </summary>
    public async Task LogCreateAsync(string entityName, int entityId, object newValues, string? description = null)
    {
        await LogAsync(
            LogType.Create,
            description ?? $"ایجاد {entityName}",
            entityName,
            entityId,
            newValues: newValues
        );
    }

    /// <summary>
    /// ثبت لاگ ویرایش
    /// </summary>
    public async Task LogUpdateAsync(string entityName, int entityId, object oldValues, object newValues, string? description = null)
    {
        await LogAsync(
            LogType.Update,
            description ?? $"ویرایش {entityName}",
            entityName,
            entityId,
            oldValues,
            newValues
        );
    }

    /// <summary>
    /// ثبت لاگ حذف
    /// </summary>
    public async Task LogDeleteAsync(string entityName, int entityId, object oldValues, string? description = null)
    {
        await LogAsync(
            LogType.Delete,
            description ?? $"حذف {entityName}",
            entityName,
            entityId,
            oldValues: oldValues
        );
    }

    /// <summary>
    /// ثبت لاگ خطا
    /// </summary>
    public async Task LogErrorAsync(Exception exception, string? description = null)
    {
        await LogAsync(
            LogType.Error,
            description ?? "خطای سیستم",
            logLevel: LogLevel.Error,
            errorDetails: $"{exception.Message}\n{exception.StackTrace}"
        );
    }

    /// <summary>
    /// ثبت لاگ تخصیص نقش
    /// </summary>
    public async Task LogAssignRoleAsync(int userId, string username, List<int> roleIds)
    {
        await LogAsync(
            LogType.AssignRole,
            $"تخصیص نقش به کاربر {username}",
            "User",
            userId,
            newValues: new { RoleIds = roleIds }
        );
    }

    /// <summary>
    /// دریافت شناسه کاربر فعلی
    /// </summary>
    private int? GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        return userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId) ? userId : null;
    }

    /// <summary>
    /// دریافت نام کاربری فعلی
    /// </summary>
    private string? GetCurrentUsername()
    {
        return _httpContextAccessor.HttpContext?.User?.Identity?.Name;
    }
}
