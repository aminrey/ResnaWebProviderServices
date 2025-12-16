using Microsoft.AspNetCore.SignalR;

/// <summary>
/// SignalR Hub برای نوتیفیکیشن‌های Real-time
/// </summary>
public class NotificationHub : Hub
{
    /// <summary>
    /// ارسال نوتیفیکیشن ایجاد کاربر جدید
    /// </summary>
    public async Task SendUserCreatedNotification(string userName)
    {
        await Clients.All.SendAsync("UserCreated", userName);
    }

    /// <summary>
    /// به‌روزرسانی تعداد کاربران آنلاین
    /// </summary>
    public async Task UpdateOnlineUsers(int count)
    {
        await Clients.All.SendAsync("OnlineUsersUpdated", count);
    }

    /// <summary>
    /// ارسال نوتیفیکیشن تخصیص نقش
    /// </summary>
    public async Task SendRoleAssignedNotification(string userName, string roleName)
    {
        await Clients.All.SendAsync("RoleAssigned", userName, roleName);
    }

    /// <summary>
    /// به‌روزرسانی آمار داشبورد
    /// </summary>
    public async Task UpdateDashboardStats(int totalUsers, int activeUsers)
    {
        await Clients.All.SendAsync("DashboardStatsUpdated", totalUsers, activeUsers);
    }
}
