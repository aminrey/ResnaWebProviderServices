using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر گزارش قیمت‌ها
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class PriceReportsController : Controller
{
    private readonly IPriceReportService _priceReportService;
    private readonly IUnitOfWork _unitOfWork;

    public PriceReportsController(
        IPriceReportService priceReportService,
        IUnitOfWork unitOfWork)
    {
        _priceReportService = priceReportService;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// صفحه اصلی گزارش قیمت‌ها
    /// </summary>
    public async Task<IActionResult> Index(PriceReportFilterViewModel? filter)
    {
        filter ??= new PriceReportFilterViewModel();
        
        // بارگذاری Dropdown ها
        await LoadDropdownsAsync();
        
        // دریافت گزارش
        var report = await _priceReportService.GetPriceReportAsync(filter);
        
        return View(report);
    }

    /// <summary>
    /// دریافت جزئیات قیمت یک آیتم (Ajax)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetItemDetails(int id)
    {
        try
        {
            var itemDetails = await _priceReportService.CalculateItemPricesAsync(id);
            return Json(new { success = true, data = itemDetails });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// دریافت خلاصه گزارش (Ajax)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetSummary()
    {
        try
        {
            var summary = await _priceReportService.GetSummaryAsync();
            return Json(new { success = true, data = summary });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// خروجی Excel
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportToExcel(PriceReportFilterViewModel? filter)
    {
        filter ??= new PriceReportFilterViewModel();
        var report = await _priceReportService.GetPriceReportAsync(filter);
        
        // ساخت CSV ساده (می‌توان بعداً با EPPlus به Excel تبدیل کرد)
        var csv = new System.Text.StringBuilder();
        
        // هدر
        csv.AppendLine("ردیف,نام آیتم,محصول پایه,دسته‌بندی,SKU,قیمت پایه,1 ماهه,3 ماهه,6 ماهه,12 ماهه,حداکثر تخفیف,وضعیت");
        
        var row = 1;
        foreach (var item in report.Items)
        {
            var price1 = item.TierPrices.FirstOrDefault(x => x.Duration == 1);
            var price3 = item.TierPrices.FirstOrDefault(x => x.Duration == 3);
            var price6 = item.TierPrices.FirstOrDefault(x => x.Duration == 6);
            var price12 = item.TierPrices.FirstOrDefault(x => x.Duration == 12);
            
            csv.AppendLine($"{row},{item.ItemTitle},{item.ProductTitle},{item.CategoryName ?? "-"},{item.SKU ?? "-"},{item.BasePrice:N0},{price1?.FinalPrice:N0},{price3?.FinalPrice:N0},{price6?.FinalPrice:N0},{price12?.FinalPrice:N0},{item.MaxDiscountPercent:N1}%,{(item.IsActive ? "فعال" : "غیرفعال")}");
            row++;
        }
        
        var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
        var bom = new byte[] { 0xEF, 0xBB, 0xBF }; // UTF-8 BOM برای Excel
        var result = bom.Concat(bytes).ToArray();
        
        return File(result, "text/csv", $"PriceReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }

    #region متدهای کمکی

    /// <summary>
    /// بارگذاری Dropdown ها
    /// </summary>
    private async Task LoadDropdownsAsync()
    {
        // محصولات پایه
        var products = await _unitOfWork.Products.GetActiveProductsAsync();
        ViewBag.Products = new SelectList(products, "Id", "Title");

        // دسته‌بندی‌ها
        var categories = await _unitOfWork.ProductCategories.GetActiveCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");

        // وضعیت‌ها
        ViewBag.StatusList = new List<SelectListItem>
        {
            new SelectListItem { Value = "", Text = "همه" },
            new SelectListItem { Value = "true", Text = "فعال" },
            new SelectListItem { Value = "false", Text = "غیرفعال" }
        };
    }

    #endregion
}
