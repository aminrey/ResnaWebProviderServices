using Microsoft.AspNetCore.SignalR;

namespace ResnaWebServices.Hubs;

/// <summary>
/// هاب SignalR برای نمایش پیشرفت پشتیبان‌گیری
/// </summary>
public class BackupProgressHub : Hub
{
    /// <summary>
    /// اتصال به گروه پیشرفت بکاپ
    /// </summary>
    public async Task JoinBackupProgress(int backupId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"backup_{backupId}");
    }

    /// <summary>
    /// قطع اتصال از گروه
    /// </summary>
    public async Task LeaveBackupProgress(int backupId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"backup_{backupId}");
    }
}
