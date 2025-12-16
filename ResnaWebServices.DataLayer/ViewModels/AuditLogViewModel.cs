using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel لاگ فعالیت
/// </summary>
public class AuditLogViewModel
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string? Username { get; set; }
    public LogType LogType { get; set; }
    public string LogTypeText { get; set; } = string.Empty;
    public LogLevel LogLevel { get; set; }
    public string LogLevelText { get; set; } = string.Empty;
    public string? EntityName { get; set; }
    public int? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? RequestUrl { get; set; }
    public string? HttpMethod { get; set; }
    public string? Description { get; set; }
    public string? ErrorDetails { get; set; }
    public long? Duration { get; set; }
    public DateTime CreatedDate { get; set; }
    public string CreatedDatePersian { get; set; } = string.Empty;
}
