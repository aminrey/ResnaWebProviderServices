using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.CustomerArea.Controllers;

/// <summary>
/// کنترلر نمایش محصولات به مشتریان
/// </summary>
[Area("CustomerArea")]
[Authorize]
public class ProductsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductsController(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // GET: CustomerArea/Products
    public async Task<IActionResult> Index(int? productId)
    {
        IEnumerable<WebProductItemViewModel> items;

        if (productId.HasValue)
        {
            // نمایش آیتم‌های یک محصول خاص
            var productItems = await _unitOfWork.ProductItems.GetByProductIdAsync(productId.Value);
            var product = await _unitOfWork.Products.GetByIdAsync(productId.Value);
            
            ViewBag.ProductTitle = product?.Title;
            ViewBag.ProductDescription = product?.Description;
            
            items = productItems
                .Where(pi => pi.IsActive)
                .Select(pi => _mapper.Map<WebProductItemViewModel>(pi))
                .ToList();
        }
        else
        {
            // نمایش همه آیتم‌های فعال
            var allItems = await _unitOfWork.ProductItems.GetActiveItemsAsync();
            items = allItems.Select(pi => _mapper.Map<WebProductItemViewModel>(pi)).ToList();
        }

        // دریافت لیست محصولات پایه برای فیلتر
        var products = await _unitOfWork.Products.GetActiveProductsAsync();
        ViewBag.Products = products.Select(p => new { p.Id, p.Title }).ToList();

        // آیتم‌های ویژه
        var featuredItems = await _unitOfWork.ProductItems.GetFeaturedItemsAsync();
        ViewBag.FeaturedItems = featuredItems
            .Select(pi => _mapper.Map<WebProductItemViewModel>(pi))
            .Take(4)
            .ToList();

        return View(items);
    }

    // GET: CustomerArea/Products/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var productItem = await _unitOfWork.ProductItems.GetWithDetailsAsync(id);
        if (productItem == null || !productItem.IsActive)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<ProductDetailViewModel>(productItem);

        // محصولات مشابه
        var relatedItems = await _unitOfWork.ProductItems.GetRelatedItemsAsync(
            productItem.WebProductId,
            productItem.Id,
            4
        );
        viewModel.RelatedProducts = relatedItems
            .Select(ri => _mapper.Map<WebProductItemViewModel>(ri))
            .ToList();

        return View(viewModel);
    }

    // GET: CustomerArea/Products/BySlug/{slug}
    [HttpGet("CustomerArea/Products/BySlug/{slug}")]
    public async Task<IActionResult> BySlug(string slug)
    {
        var productItem = await _unitOfWork.ProductItems.GetBySlugAsync(slug);
        if (productItem == null || !productItem.IsActive)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id = productItem.Id });
    }

    // GET: CustomerArea/Products/Search
    public async Task<IActionResult> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return RedirectToAction(nameof(Index));
        }

        var allItems = await _unitOfWork.ProductItems.GetActiveItemsAsync();
        var searchResults = allItems
            .Where(pi => 
                pi.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                pi.TitleEn.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                (pi.Description != null && pi.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                (pi.SKU != null && pi.SKU.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            )
            .Select(pi => _mapper.Map<WebProductItemViewModel>(pi))
            .ToList();

        ViewBag.Keyword = keyword;
        ViewBag.SearchResultsCount = searchResults.Count;

        return View("Index", searchResults);
    }

    // GET: CustomerArea/Products/Featured
    public async Task<IActionResult> Featured()
    {
        var featuredItems = await _unitOfWork.ProductItems.GetFeaturedItemsAsync();
        var viewModel = featuredItems
            .Select(pi => _mapper.Map<WebProductItemViewModel>(pi))
            .ToList();

        ViewBag.Title = "محصولات ویژه";

        return View("Index", viewModel);
    }
}
