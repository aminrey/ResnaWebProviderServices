using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// اینترفیس سرویس تأییدات سفارش
/// </summary>
public interface IOrderApprovalService
{
    /// <summary>
    /// ایجاد رکوردهای تأیید برای سفارش
    /// </summary>
    Task CreateApprovalsForOrderAsync(int orderId, OrderApprovalSteps requiredSteps);

    /// <summary>
    /// تأیید یک مرحله
    /// </summary>
    Task<ApprovalActionResult> ApproveStepAsync(int approvalId, int userId, string? comments = null);

    /// <summary>
    /// رد یک مرحله
    /// </summary>
    Task<ApprovalActionResult> RejectStepAsync(int approvalId, int userId, string comments);

    /// <summary>
    /// رد شده (قابل اصلاح)
    /// </summary>
    Task<ApprovalActionResult> SkipStepAsync(int approvalId, int userId, string? comments = null);

    /// <summary>
    /// دریافت تأییدات در انتظار برای یک نقش
    /// </summary>
    Task<List<ApprovalListViewModel>> GetPendingApprovalsAsync(OrderApprovalSteps step);

    /// <summary>
    /// دریافت تأییدات سفارش
    /// </summary>
    Task<List<ApprovalViewModel>> GetOrderApprovalsAsync(int orderId);

    /// <summary>
    /// بررسی آیا همه مراحل تأیید شده‌اند
    /// </summary>
    Task<bool> AreAllStepsApprovedAsync(int orderId);

    /// <summary>
    /// دریافت مرحله فعلی
    /// </summary>
    Task<ApprovalViewModel?> GetCurrentPendingStepAsync(int orderId);

    /// <summary>
    /// دریافت آمار تأییدات در انتظار
    /// </summary>
    Task<Dictionary<OrderApprovalSteps, int>> GetPendingCountsAsync();

    /// <summary>
    /// دریافت نام نقش برای مرحله
    /// </summary>
    string GetRoleForStep(OrderApprovalSteps step);

    /// <summary>
    /// دریافت مراحل مجاز برای نقش‌های کاربر
    /// </summary>
    List<OrderApprovalSteps> GetStepsForRoles(IEnumerable<string> roles);
}

/// <summary>
/// سرویس تأییدات سفارش
/// </summary>
public class OrderApprovalService : IOrderApprovalService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;

    // نگاشت مراحل به نقش‌ها
    private static readonly Dictionary<OrderApprovalSteps, string> StepRoleMapping = new()
    {
        { OrderApprovalSteps.Accounting, "Accountant" },
        { OrderApprovalSteps.DocumentReview, "DocumentReviewer" },
        { OrderApprovalSteps.TechnicalManager, "TechnicalManager" },
        { OrderApprovalSteps.Delivery, "DeliveryManager" },
        { OrderApprovalSteps.Supervisor, "Supervisor" }
    };

    // ترتیب مراحل
    private static readonly Dictionary<OrderApprovalSteps, int> StepOrderMapping = new()
    {
        { OrderApprovalSteps.Accounting, 1 },
        { OrderApprovalSteps.DocumentReview, 2 },
        { OrderApprovalSteps.TechnicalManager, 3 },
        { OrderApprovalSteps.Delivery, 4 },
        { OrderApprovalSteps.Supervisor, 5 }
    };

    public OrderApprovalService(IUnitOfWork unitOfWork, AuditLogService auditLogService)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
    }

    /// <summary>
    /// ایجاد رکوردهای تأیید برای سفارش
    /// </summary>
    public async Task CreateApprovalsForOrderAsync(int orderId, OrderApprovalSteps requiredSteps)
    {
        if (requiredSteps == OrderApprovalSteps.None)
            return;

        // حذف تأییدات قبلی (اگر وجود داشت)
        await _unitOfWork.OrderApprovals.DeleteByOrderIdAsync(orderId);
        await _unitOfWork.SaveChangesAsync();

        // ایجاد رکورد برای هر مرحله
        foreach (OrderApprovalSteps step in Enum.GetValues<OrderApprovalSteps>())
        {
            if (step == OrderApprovalSteps.None)
                continue;

            if (requiredSteps.HasFlag(step))
            {
                var approval = new WebOrderApproval
                {
                    OrderId = orderId,
                    Step = step,
                    Status = ApprovalStatus.Pending,
                    StepOrder = StepOrderMapping.GetValueOrDefault(step, 99),
                    DueDateHours = GetDefaultDueDateHours(step),
                    CreatedDate = DateTime.Now
                };

                // محاسبه تاریخ سررسید
                if (approval.DueDateHours.HasValue)
                {
                    approval.DueDate = DateTime.Now.AddHours(approval.DueDateHours.Value);
                }

                await _unitOfWork.OrderApprovals.AddAsync(approval);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }

    /// <summary>
    /// تأیید یک مرحله
    /// </summary>
    public async Task<ApprovalActionResult> ApproveStepAsync(int approvalId, int userId, string? comments = null)
    {
        var approval = await _unitOfWork.OrderApprovals.GetByIdAsync(approvalId);
        if (approval == null)
            return new ApprovalActionResult { Success = false, Message = "تأیید یافت نشد" };

        if (approval.Status != ApprovalStatus.Pending)
            return new ApprovalActionResult { Success = false, Message = "این مرحله قبلاً پردازش شده است" };

        // بررسی ترتیب - آیا مراحل قبلی تأیید شده‌اند؟
        var previousPending = await GetPreviousPendingStepAsync(approval.OrderId, approval.StepOrder);
        if (previousPending != null)
            return new ApprovalActionResult 
            { 
                Success = false, 
                Message = $"ابتدا باید مرحله «{GetStepDisplayName(previousPending.Step)}» تأیید شود" 
            };

        approval.Status = ApprovalStatus.Approved;
        approval.ActionByUserId = userId;
        approval.ActionDate = DateTime.Now;
        approval.Comments = comments;
        approval.ModifiedDate = DateTime.Now;

        _unitOfWork.OrderApprovals.Update(approval);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogUpdateAsync("WebOrderApproval", approval.Id, 
            new { Status = "Pending" }, 
            new { Status = "Approved", UserId = userId }, 
            $"تأیید مرحله {GetStepDisplayName(approval.Step)} برای سفارش #{approval.OrderId}");

        // بررسی آیا همه مراحل تأیید شده‌اند
        var allApproved = await AreAllStepsApprovedAsync(approval.OrderId);

        return new ApprovalActionResult 
        { 
            Success = true, 
            Message = "مرحله با موفقیت تأیید شد",
            AllStepsCompleted = allApproved,
            OrderId = approval.OrderId
        };
    }

    /// <summary>
    /// رد یک مرحله
    /// </summary>
    public async Task<ApprovalActionResult> RejectStepAsync(int approvalId, int userId, string comments)
    {
        if (string.IsNullOrWhiteSpace(comments))
            return new ApprovalActionResult { Success = false, Message = "دلیل رد الزامی است" };

        var approval = await _unitOfWork.OrderApprovals.GetByIdAsync(approvalId);
        if (approval == null)
            return new ApprovalActionResult { Success = false, Message = "تأیید یافت نشد" };

        if (approval.Status != ApprovalStatus.Pending)
            return new ApprovalActionResult { Success = false, Message = "این مرحله قبلاً پردازش شده است" };

        approval.Status = ApprovalStatus.Rejected;
        approval.ActionByUserId = userId;
        approval.ActionDate = DateTime.Now;
        approval.Comments = comments;
        approval.ModifiedDate = DateTime.Now;

        _unitOfWork.OrderApprovals.Update(approval);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogUpdateAsync("WebOrderApproval", approval.Id, 
            new { Status = "Pending" }, 
            new { Status = "Rejected", UserId = userId, Comments = comments }, 
            $"رد مرحله {GetStepDisplayName(approval.Step)} برای سفارش #{approval.OrderId}");

        return new ApprovalActionResult 
        { 
            Success = true, 
            Message = "مرحله رد شد",
            OrderId = approval.OrderId
        };
    }

    /// <summary>
    /// رد شده (قابل اصلاح)
    /// </summary>
    public async Task<ApprovalActionResult> SkipStepAsync(int approvalId, int userId, string? comments = null)
    {
        var approval = await _unitOfWork.OrderApprovals.GetByIdAsync(approvalId);
        if (approval == null)
            return new ApprovalActionResult { Success = false, Message = "تأیید یافت نشد" };

        if (approval.Status != ApprovalStatus.Pending)
            return new ApprovalActionResult { Success = false, Message = "این مرحله قبلاً پردازش شده است" };

        approval.Status = ApprovalStatus.Skip;
        approval.ActionByUserId = userId;
        approval.ActionDate = DateTime.Now;
        approval.Comments = comments ?? "رد شده توسط مدیر";
        approval.ModifiedDate = DateTime.Now;

        _unitOfWork.OrderApprovals.Update(approval);
        await _unitOfWork.SaveChangesAsync();

        // بررسی آیا همه مراحل تأیید شده‌اند
        var allApproved = await AreAllStepsApprovedAsync(approval.OrderId);

        return new ApprovalActionResult 
        { 
            Success = true, 
            Message = "مرحله رد شد (قابل اصلاح)",
            AllStepsCompleted = allApproved,
            OrderId = approval.OrderId
        };
    }

    /// <summary>
    /// دریافت تأییدات در انتظار برای یک نقش
    /// </summary>
    public async Task<List<ApprovalListViewModel>> GetPendingApprovalsAsync(OrderApprovalSteps step)
    {
        var approvals = await _unitOfWork.OrderApprovals.GetPendingWithOrderDetailsAsync(step);
        
        return approvals.Select(a => new ApprovalListViewModel
        {
            Id = a.Id,
            OrderId = a.OrderId,
            OrderNumber = a.Order?.OrderNumber ?? "",
            CustomerName = a.Order?.User != null ? $"{a.Order.User.FirstName} {a.Order.User.LastName}" : "",
            CustomerEmail = a.Order?.User?.Email ?? "",
            OrderTotal = a.Order?.Total ?? 0,
            Step = a.Step,
            StepDisplayName = GetStepDisplayName(a.Step),
            Status = a.Status,
            DueDate = a.DueDate,
            IsOverdue = a.DueDate.HasValue && a.DueDate.Value < DateTime.Now,
            CreatedDate = a.CreatedDate,
            OrderItems = a.Order?.Items?.Select(i => new OrderItemSummaryViewModel
            {
                ProductTitle = i.ProductTitle,
                Quantity = i.Quantity,
                Total = i.Total
            }).ToList() ?? new List<OrderItemSummaryViewModel>()
        }).ToList();
    }

    /// <summary>
    /// دریافت تأییدات سفارش
    /// </summary>
    public async Task<List<ApprovalViewModel>> GetOrderApprovalsAsync(int orderId)
    {
        var approvals = await _unitOfWork.OrderApprovals.GetByOrderIdAsync(orderId);
        
        return approvals.Select(a => new ApprovalViewModel
        {
            Id = a.Id,
            OrderId = a.OrderId,
            Step = a.Step,
            StepDisplayName = GetStepDisplayName(a.Step),
            StepOrder = a.StepOrder,
            Status = a.Status,
            StatusDisplayName = GetStatusDisplayName(a.Status),
            ActionByUserId = a.ActionByUserId,
            ActionByUserName = a.ActionByUser != null ? $"{a.ActionByUser.FirstName} {a.ActionByUser.LastName}" : null,
            ActionDate = a.ActionDate,
            Comments = a.Comments,
            DueDate = a.DueDate,
            IsOverdue = a.DueDate.HasValue && a.DueDate.Value < DateTime.Now && a.Status == ApprovalStatus.Pending,
            CreatedDate = a.CreatedDate
        }).ToList();
    }

    /// <summary>
    /// بررسی آیا همه مراحل تأیید شده‌اند
    /// </summary>
    public async Task<bool> AreAllStepsApprovedAsync(int orderId)
    {
        return await _unitOfWork.OrderApprovals.AreAllStepsApprovedAsync(orderId);
    }

    /// <summary>
    /// دریافت مرحله فعلی
    /// </summary>
    public async Task<ApprovalViewModel?> GetCurrentPendingStepAsync(int orderId)
    {
        var approval = await _unitOfWork.OrderApprovals.GetCurrentPendingStepAsync(orderId);
        if (approval == null)
            return null;

        return new ApprovalViewModel
        {
            Id = approval.Id,
            OrderId = approval.OrderId,
            Step = approval.Step,
            StepDisplayName = GetStepDisplayName(approval.Step),
            StepOrder = approval.StepOrder,
            Status = approval.Status,
            StatusDisplayName = GetStatusDisplayName(approval.Status),
            DueDate = approval.DueDate,
            IsOverdue = approval.DueDate.HasValue && approval.DueDate.Value < DateTime.Now,
            CreatedDate = approval.CreatedDate
        };
    }

    /// <summary>
    /// دریافت آمار تأییدات در انتظار
    /// </summary>
    public async Task<Dictionary<OrderApprovalSteps, int>> GetPendingCountsAsync()
    {
        return await _unitOfWork.OrderApprovals.GetPendingCountsByStepAsync();
    }

    /// <summary>
    /// دریافت نام نقش برای مرحله
    /// </summary>
    public string GetRoleForStep(OrderApprovalSteps step)
    {
        return StepRoleMapping.GetValueOrDefault(step, "Admin");
    }

    /// <summary>
    /// دریافت مراحل مجاز برای نقش‌های کاربر
    /// </summary>
    public List<OrderApprovalSteps> GetStepsForRoles(IEnumerable<string> roles)
    {
        var steps = new List<OrderApprovalSteps>();
        
        foreach (var role in roles)
        {
            // Admin و SuperAdmin به همه مراحل دسترسی دارند
            if (role is "Admin" or "SuperAdmin")
            {
                return Enum.GetValues<OrderApprovalSteps>()
                    .Where(s => s != OrderApprovalSteps.None)
                    .ToList();
            }

            // سایر نقش‌ها
            var step = StepRoleMapping.FirstOrDefault(x => x.Value == role).Key;
            if (step != OrderApprovalSteps.None)
            {
                steps.Add(step);
            }
        }

        return steps.Distinct().ToList();
    }

    #region Private Methods

    private async Task<WebOrderApproval?> GetPreviousPendingStepAsync(int orderId, int currentStepOrder)
    {
        var approvals = await _unitOfWork.OrderApprovals.GetByOrderIdAsync(orderId);
        return approvals
            .Where(a => a.StepOrder < currentStepOrder && a.Status == ApprovalStatus.Pending)
            .OrderBy(a => a.StepOrder)
            .FirstOrDefault();
    }

    private static int GetDefaultDueDateHours(OrderApprovalSteps step)
    {
        return step switch
        {
            OrderApprovalSteps.Accounting => 24,
            OrderApprovalSteps.DocumentReview => 48,
            OrderApprovalSteps.TechnicalManager => 48,
            OrderApprovalSteps.Delivery => 24,
            OrderApprovalSteps.Supervisor => 72,
            _ => 48
        };
    }

    private static string GetStepDisplayName(OrderApprovalSteps step)
    {
        return step switch
        {
            OrderApprovalSteps.Accounting => "تأیید حسابداری",
            OrderApprovalSteps.DocumentReview => "بررسی مدارک",
            OrderApprovalSteps.TechnicalManager => "تأیید مدیر فنی",
            OrderApprovalSteps.Delivery => "تحویل به مشتری",
            OrderApprovalSteps.Supervisor => "تأیید ناظر",
            _ => step.ToString()
        };
    }

    private static string GetStatusDisplayName(ApprovalStatus status)
    {
        return status switch
        {
            ApprovalStatus.Pending => "در انتظار",
            ApprovalStatus.Approved => "تأیید شده",
            ApprovalStatus.Rejected => "رد شده",
            ApprovalStatus.Skip => "رد شده (قابل اصلاح)",
            _ => status.ToString()
        };
    }

    #endregion
}

#region ViewModels

/// <summary>
/// نتیجه عملیات تأیید
/// </summary>
public class ApprovalActionResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public bool AllStepsCompleted { get; set; }
    public int OrderId { get; set; }
}

/// <summary>
/// ViewModel تأیید
/// </summary>
public class ApprovalViewModel
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public OrderApprovalSteps Step { get; set; }
    public string StepDisplayName { get; set; } = "";
    public int StepOrder { get; set; }
    public ApprovalStatus Status { get; set; }
    public string StatusDisplayName { get; set; } = "";
    public int? ActionByUserId { get; set; }
    public string? ActionByUserName { get; set; }
    public DateTime? ActionDate { get; set; }
    public string? Comments { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsOverdue { get; set; }
    public DateTime CreatedDate { get; set; }
}

/// <summary>
/// ViewModel لیست تأییدات
/// </summary>
public class ApprovalListViewModel
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public decimal OrderTotal { get; set; }
    public OrderApprovalSteps Step { get; set; }
    public string StepDisplayName { get; set; } = "";
    public ApprovalStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsOverdue { get; set; }
    public DateTime CreatedDate { get; set; }
    public List<OrderItemSummaryViewModel> OrderItems { get; set; } = new();
}

/// <summary>
/// خلاصه آیتم سفارش
/// </summary>
public class OrderItemSummaryViewModel
{
    public string ProductTitle { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Total { get; set; }
}

/// <summary>
/// نتیجه بررسی مراحل تأیید کارتابل
/// </summary>
public class ApprovalCheckResult
{
    /// <summary>
    /// آیا همه مراحل تأیید شده‌اند
    /// </summary>
    public bool AllApproved { get; set; }

    /// <summary>
    /// آیا سفارش نیاز به تأیید کارتابل دارد
    /// </summary>
    public bool RequiresApproval { get; set; }

    /// <summary>
    /// مراحل تأیید نشده
    /// </summary>
    public List<PendingApprovalInfo> PendingSteps { get; set; } = new();

    /// <summary>
    /// پیام خلاصه
    /// </summary>
    public string Message { get; set; } = "";
}

/// <summary>
/// اطلاعات مرحله تأیید نشده
/// </summary>
public class PendingApprovalInfo
{
    public int ApprovalId { get; set; }
    public OrderApprovalSteps Step { get; set; }
    public string StepDisplayName { get; set; } = "";
    public ApprovalStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsOverdue { get; set; }
}

/// <summary>
/// نتیجه فعال‌سازی سفارش
/// </summary>
public class ActivationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public bool HasWarning { get; set; }
    public string? WarningMessage { get; set; }
    public int OrderId { get; set; }
    public string? OrderNumber { get; set; }
    public int ServicesCreated { get; set; }
    public List<string> ServiceNumbers { get; set; } = new();
}

/// <summary>
/// نتیجه غیرفعال‌سازی سفارش
/// </summary>
public class DeactivationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public int OrderId { get; set; }
    public string? OrderNumber { get; set; }
    public int SuspendedServicesCount { get; set; }
    public List<string> SuspendedServiceNumbers { get; set; } = new();
    public string? Reason { get; set; }
}

/// <summary>
/// نتیجه فعال‌سازی مجدد سفارش
/// </summary>
public class ReactivationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public int OrderId { get; set; }
    public string? OrderNumber { get; set; }
    public int ReactivatedServicesCount { get; set; }
    public List<string> ReactivatedServiceNumbers { get; set; } = new();
    public string? Notes { get; set; }
}

#endregion
