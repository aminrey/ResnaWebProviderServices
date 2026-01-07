using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری تأییدات سفارش
/// </summary>
public class WebOrderApprovalRepository : GenericRepository<WebOrderApproval>, IWebOrderApprovalRepository
{
    public WebOrderApprovalRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت تأییدات سفارش
    /// </summary>
    public async Task<IEnumerable<WebOrderApproval>> GetByOrderIdAsync(int orderId)
    {
        return await _context.Set<WebOrderApproval>()
            .Include(a => a.ActionByUser)
            .Where(a => a.OrderId == orderId && !a.IsDeleted)
            .OrderBy(a => a.StepOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تأیید با سفارش و مرحله
    /// </summary>
    public async Task<WebOrderApproval?> GetByOrderAndStepAsync(int orderId, OrderApprovalSteps step)
    {
        return await _context.Set<WebOrderApproval>()
            .Include(a => a.ActionByUser)
            .FirstOrDefaultAsync(a => a.OrderId == orderId && a.Step == step && !a.IsDeleted);
    }

    /// <summary>
    /// دریافت تأییدات در انتظار برای یک نقش
    /// </summary>
    public async Task<IEnumerable<WebOrderApproval>> GetPendingByStepAsync(OrderApprovalSteps step)
    {
        return await _context.Set<WebOrderApproval>()
            .Include(a => a.Order)
                .ThenInclude(o => o.User)
            .Include(a => a.Order)
                .ThenInclude(o => o.Status)
            .Where(a => a.Step == step && a.Status == ApprovalStatus.Pending && !a.IsDeleted)
            .OrderBy(a => a.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تأییدات در انتظار برای چند مرحله
    /// </summary>
    public async Task<IEnumerable<WebOrderApproval>> GetPendingByStepsAsync(IEnumerable<OrderApprovalSteps> steps)
    {
        return await _context.Set<WebOrderApproval>()
            .Include(a => a.Order)
                .ThenInclude(o => o.User)
            .Include(a => a.Order)
                .ThenInclude(o => o.Status)
            .Where(a => steps.Contains(a.Step) && a.Status == ApprovalStatus.Pending && !a.IsDeleted)
            .OrderBy(a => a.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// بررسی آیا همه مراحل تأیید شده‌اند
    /// </summary>
    public async Task<bool> AreAllStepsApprovedAsync(int orderId)
    {
        var approvals = await _context.Set<WebOrderApproval>()
            .Where(a => a.OrderId == orderId && !a.IsDeleted)
            .ToListAsync();

        if (!approvals.Any())
            return true; // اگر مرحله‌ای نیست، تأیید شده محسوب می‌شود

        return approvals.All(a => a.Status == ApprovalStatus.Approved || a.Status == ApprovalStatus.Skip);
    }

    /// <summary>
    /// دریافت مرحله فعلی (اولین مرحله در انتظار)
    /// </summary>
    public async Task<WebOrderApproval?> GetCurrentPendingStepAsync(int orderId)
    {
        return await _context.Set<WebOrderApproval>()
            .Include(a => a.Order)
            .Where(a => a.OrderId == orderId && a.Status == ApprovalStatus.Pending && !a.IsDeleted)
            .OrderBy(a => a.StepOrder)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// دریافت تأییدات با جزئیات سفارش
    /// </summary>
    public async Task<IEnumerable<WebOrderApproval>> GetPendingWithOrderDetailsAsync(OrderApprovalSteps step)
    {
        return await _context.Set<WebOrderApproval>()
            .Include(a => a.Order)
                .ThenInclude(o => o.User)
            .Include(a => a.Order)
                .ThenInclude(o => o.Status)
            .Include(a => a.Order)
                .ThenInclude(o => o.Items.Where(i => !i.IsDeleted))
                    .ThenInclude(i => i.ProductItem)
            .Where(a => a.Step == step && a.Status == ApprovalStatus.Pending && !a.IsDeleted)
            .OrderBy(a => a.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// حذف تأییدات سفارش
    /// </summary>
    public async Task DeleteByOrderIdAsync(int orderId)
    {
        var approvals = await _context.Set<WebOrderApproval>()
            .Where(a => a.OrderId == orderId)
            .ToListAsync();

        foreach (var approval in approvals)
        {
            approval.IsDeleted = true;
            approval.DeletedDate = DateTime.Now;
        }
    }

    /// <summary>
    /// شمارش تأییدات در انتظار برای هر مرحله
    /// </summary>
    public async Task<Dictionary<OrderApprovalSteps, int>> GetPendingCountsByStepAsync()
    {
        var counts = await _context.Set<WebOrderApproval>()
            .Where(a => a.Status == ApprovalStatus.Pending && !a.IsDeleted)
            .GroupBy(a => a.Step)
            .Select(g => new { Step = g.Key, Count = g.Count() })
            .ToListAsync();

        return counts.ToDictionary(x => x.Step, x => x.Count);
    }
}
