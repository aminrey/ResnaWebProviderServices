using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;
using System.Security.Claims;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر کارتابل تأیید سفارشات - حسابداری
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin,Accountant")]
public class ApprovalAccountingController : Controller
{
    private readonly IOrderApprovalService _approvalService;
    private readonly IOrderService _orderService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;

    public ApprovalAccountingController(
        IOrderApprovalService approvalService,
        IOrderService orderService,
        IUnitOfWork unitOfWork,
        AuditLogService auditLogService)
    {
        _approvalService = approvalService;
        _orderService = orderService;
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
    }

    /// <summary>
    /// لیست سفارشات در انتظار تأیید حسابداری
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var pendingApprovals = await _approvalService.GetPendingApprovalsAsync(OrderApprovalSteps.Accounting);
        ViewBag.StepName = "تأیید حسابداری";
        ViewBag.StepKey = "Accounting";
        return View("~/Areas/AdminArea/Views/ApprovalWorkflow/Index.cshtml", pendingApprovals);
    }

    /// <summary>
    /// جزئیات سفارش برای تأیید
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        var approval = await _unitOfWork.OrderApprovals.GetByIdAsync(id);
        if (approval == null || approval.Step != OrderApprovalSteps.Accounting)
            return NotFound();

        var order = await _orderService.GetOrderAsync(approval.OrderId);
        if (order == null)
            return NotFound();

        ViewBag.Approval = await _approvalService.GetOrderApprovalsAsync(approval.OrderId);
        ViewBag.ApprovalId = id;
        ViewBag.StepName = "تأیید حسابداری";
        return View("~/Areas/AdminArea/Views/ApprovalWorkflow/Details.cshtml", order);
    }

    /// <summary>
    /// تأیید سفارش
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? comments)
    {
        var userId = GetCurrentUserId();
        var result = await _approvalService.ApproveStepAsync(id, userId, comments);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["SuccessMessage"] = result.Message;

        // اگر همه مراحل تأیید شدند، فعال‌سازی سفارش
        if (result.AllStepsCompleted)
        {
            await ActivateOrderIfAllApprovedAsync(result.OrderId);
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// رد سفارش
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string comments)
    {
        if (string.IsNullOrWhiteSpace(comments))
        {
            TempData["ErrorMessage"] = "دلیل رد الزامی است";
            return RedirectToAction(nameof(Details), new { id });
        }

        var userId = GetCurrentUserId();
        var result = await _approvalService.RejectStepAsync(id, userId, comments);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["SuccessMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
    }

    private async Task ActivateOrderIfAllApprovedAsync(int orderId)
    {
        try
        {
            // ابتدا تأیید سفارش
            var userId = GetCurrentUserId();
            await _orderService.ConfirmOrderAsync(orderId, userId, "[تأیید خودکار پس از تکمیل مراحل]");
            
            // سپس فعال‌سازی
            await _orderService.ActivateOrderAsync(orderId);
            
            TempData["SuccessMessage"] = "سفارش با موفقیت فعال شد";
        }
        catch (Exception ex)
        {
            TempData["WarningMessage"] = $"مراحل تأیید تکمیل شد اما خطا در فعال‌سازی: {ex.Message}";
        }
    }
}
