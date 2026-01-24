using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities.Ticketing;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری تیکت
/// </summary>
public class WebTicketRepository : GenericRepository<WebTicket>, IWebTicketRepository
{
    public WebTicketRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت تیکت با شماره
    /// </summary>
    public async Task<WebTicket?> GetByNumberAsync(string ticketNumber)
    {
        return await _dbSet
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TicketNumber == ticketNumber && !t.IsDeleted);
    }

    /// <summary>
    /// دریافت تیکت با جزئیات کامل
    /// </summary>
    public async Task<WebTicket?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.User)
            .Include(t => t.AssignedToUser)
            .Include(t => t.ClosedByUser)
            .Include(t => t.Order)
            .Include(t => t.Service)
            .Include(t => t.ProductItem)
            .Include(t => t.Messages.Where(m => !m.IsDeleted))
                .ThenInclude(m => m.Sender)
            .Include(t => t.Messages.Where(m => !m.IsDeleted))
                .ThenInclude(m => m.Attachments.Where(a => !a.IsDeleted))
            .Include(t => t.AssignmentHistory.Where(h => !h.IsDeleted))
                .ThenInclude(h => h.AssignedByUser)
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
    }

    /// <summary>
    /// دریافت تیکت‌های کاربر
    /// </summary>
    public async Task<IEnumerable<WebTicket>> GetUserTicketsAsync(int userId)
    {
        return await _dbSet
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Where(t => t.UserId == userId && !t.IsDeleted)
            .OrderByDescending(t => t.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تیکت‌های یک بخش
    /// </summary>
    public async Task<IEnumerable<WebTicket>> GetDepartmentTicketsAsync(OrderApprovalSteps department)
    {
        return await _dbSet
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.User)
            .Include(t => t.AssignedToUser)
            .Where(t => t.CurrentDepartment == department && !t.IsDeleted && !t.Status.IsFinal)
            .OrderByDescending(t => t.Priority.SortValue)
            .ThenBy(t => t.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تیکت‌های تخصیص داده شده به کاربر
    /// </summary>
    public async Task<IEnumerable<WebTicket>> GetAssignedTicketsAsync(int userId)
    {
        return await _dbSet
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.User)
            .Where(t => t.AssignedToUserId == userId && !t.IsDeleted && !t.Status.IsFinal)
            .OrderByDescending(t => t.Priority.SortValue)
            .ThenBy(t => t.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// جستجو و فیلتر تیکت‌ها با صفحه‌بندی
    /// </summary>
    public async Task<(IEnumerable<WebTicket> Items, int TotalCount)> SearchTicketsAsync(TicketFilterDto filter)
    {
        var query = _dbSet
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.User)
            .Include(t => t.AssignedToUser)
            .Where(t => !t.IsDeleted)
            .AsQueryable();

        // اعمال فیلترها
        if (filter.StatusId.HasValue)
            query = query.Where(t => t.StatusId == filter.StatusId.Value);

        if (filter.PriorityId.HasValue)
            query = query.Where(t => t.PriorityId == filter.PriorityId.Value);

        if (filter.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);

        if (filter.Department.HasValue)
            query = query.Where(t => t.CurrentDepartment == filter.Department.Value);

        if (filter.AssignedToUserId.HasValue)
            query = query.Where(t => t.AssignedToUserId == filter.AssignedToUserId.Value);

        if (filter.HasAttachment.HasValue)
            query = query.Where(t => t.HasAttachment == filter.HasAttachment.Value);

        if (filter.IsSlaBreached.HasValue && filter.IsSlaBreached.Value)
            query = query.Where(t => t.IsFirstResponseSlaBreached || t.IsResolutionSlaBreached);

        if (filter.FromDate.HasValue)
            query = query.Where(t => t.CreatedDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(t => t.CreatedDate <= filter.ToDate.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var searchText = filter.SearchText.Trim().ToLower();
            query = query.Where(t =>
                t.TicketNumber.ToLower().Contains(searchText) ||
                t.Subject.ToLower().Contains(searchText) ||
                t.User.FirstName!.ToLower().Contains(searchText) ||
                t.User.LastName!.ToLower().Contains(searchText));
        }

        // شمارش کل
        var totalCount = await query.CountAsync();

        // مرتب‌سازی
        query = filter.SortBy switch
        {
            "Priority" => filter.SortDescending
                ? query.OrderByDescending(t => t.Priority.SortValue)
                : query.OrderBy(t => t.Priority.SortValue),
            "Status" => filter.SortDescending
                ? query.OrderByDescending(t => t.Status.DisplayOrder)
                : query.OrderBy(t => t.Status.DisplayOrder),
            "LastReplyDate" => filter.SortDescending
                ? query.OrderByDescending(t => t.LastReplyDate)
                : query.OrderBy(t => t.LastReplyDate),
            _ => filter.SortDescending
                ? query.OrderByDescending(t => t.CreatedDate)
                : query.OrderBy(t => t.CreatedDate)
        };

        // صفحه‌بندی
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <summary>
    /// شمارش تیکت‌های باز کاربر
    /// </summary>
    public async Task<int> CountOpenTicketsAsync(int userId)
    {
        return await _dbSet
            .Include(t => t.Status)
            .CountAsync(t => t.UserId == userId && !t.IsDeleted && !t.Status.IsFinal);
    }

    /// <summary>
    /// شمارش تیکت‌های یک بخش
    /// </summary>
    public async Task<int> CountDepartmentTicketsAsync(OrderApprovalSteps department)
    {
        return await _dbSet
            .Include(t => t.Status)
            .CountAsync(t => t.CurrentDepartment == department && !t.IsDeleted && !t.Status.IsFinal);
    }

    /// <summary>
    /// تولید شماره تیکت جدید
    /// </summary>
    public async Task<string> GenerateTicketNumberAsync()
    {
        // فرمت: TKT-YYYYMMDD-XXXX
        var today = DateTime.Now;
        var dateStr = today.ToString("yyyyMMdd");
        var prefix = $"TKT-{dateStr}-";

        // پیدا کردن آخرین شماره امروز
        var lastTicket = await _dbSet
            .Where(t => t.TicketNumber.StartsWith(prefix))
            .OrderByDescending(t => t.TicketNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastTicket != null)
        {
            var lastNumberStr = lastTicket.TicketNumber.Replace(prefix, "");
            if (int.TryParse(lastNumberStr, out var lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return $"{prefix}{nextNumber:D4}";
    }

    /// <summary>
    /// بررسی مالکیت تیکت
    /// </summary>
    public async Task<bool> IsTicketOwnerAsync(int ticketId, int userId)
    {
        return await _dbSet.AnyAsync(t => t.Id == ticketId && t.UserId == userId && !t.IsDeleted);
    }
}
