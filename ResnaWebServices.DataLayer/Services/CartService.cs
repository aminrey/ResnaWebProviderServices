using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// اینترفیس سرویس سبد خرید
/// </summary>
public interface ICartService
{
    /// <summary>
    /// دریافت سبد خرید کاربر
    /// </summary>
    Task<CartViewModel?> GetCartAsync(int userId);

    /// <summary>
    /// افزودن آیتم به سبد خرید
    /// </summary>
    Task<CartViewModel> AddToCartAsync(int userId, AddToCartDto dto);

    /// <summary>
    /// به‌روزرسانی آیتم سبد خرید
    /// </summary>
    Task<CartViewModel> UpdateCartItemAsync(int userId, UpdateCartItemDto dto);

    /// <summary>
    /// حذف آیتم از سبد خرید
    /// </summary>
    Task<CartViewModel> RemoveFromCartAsync(int userId, int cartItemId);

    /// <summary>
    /// خالی کردن سبد خرید
    /// </summary>
    Task ClearCartAsync(int userId);

    /// <summary>
    /// اعمال کد تخفیف
    /// </summary>
    Task<(bool Success, string Message, CartViewModel? Cart)> ApplyDiscountCodeAsync(int userId, string discountCode);

    /// <summary>
    /// حذف کد تخفیف
    /// </summary>
    Task<CartViewModel> RemoveDiscountCodeAsync(int userId);

    /// <summary>
    /// دریافت تعداد آیتم‌های سبد خرید
    /// </summary>
    Task<int> GetCartItemCountAsync(int userId);

    /// <summary>
    /// محاسبه مجدد قیمت‌های سبد خرید
    /// </summary>
    Task<CartViewModel> RecalculateCartAsync(int userId);
}

/// <summary>
/// سرویس سبد خرید
/// </summary>
public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPricingService _pricingService;

    public CartService(IUnitOfWork unitOfWork, IPricingService pricingService)
    {
        _unitOfWork = unitOfWork;
        _pricingService = pricingService;
    }

    /// <summary>
    /// دریافت سبد خرید کاربر
    /// </summary>
    public async Task<CartViewModel?> GetCartAsync(int userId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartWithItemsByUserIdAsync(userId);
        if (cart == null)
            return null;

        return MapToViewModel(cart);
    }

    /// <summary>
    /// افزودن آیتم به سبد خرید
    /// </summary>
    public async Task<CartViewModel> AddToCartAsync(int userId, AddToCartDto dto)
    {
        // دریافت یا ایجاد سبد خرید
        var cart = await GetOrCreateCartAsync(userId);

        // بررسی وجود آیتم در سبد (فقط بر اساس ProductItemId)
        var existingItem = await _unitOfWork.CartItems
            .GetByCartAndProductItemAsync(cart.Id, dto.ProductItemId);


        if (existingItem != null)
        {
            // افزایش تعداد
            existingItem.Quantity += dto.Quantity;
            await RecalculateCartItemAsync(existingItem);
            _unitOfWork.CartItems.Update(existingItem);
        }
        else
        {
            // افزودن آیتم جدید
            var productItem = await _unitOfWork.ProductItems.GetByIdAsync(dto.ProductItemId);
            if (productItem == null)
                throw new InvalidOperationException("محصول یافت نشد");

            // مدت زمان از ProductItem گرفته می‌شود نه از ورودی کاربر
            var durationMonths = productItem.DurationMonths > 0 ? productItem.DurationMonths : 1;

            var cartItem = new WebCartItem
            {
                CartId = cart.Id,
                ProductItemId = dto.ProductItemId,
                Quantity = dto.Quantity,
                DurationMonths = durationMonths,
                UnitPrice = productItem.BasePrice ?? 0
            };

            await RecalculateCartItemAsync(cartItem);
            await _unitOfWork.CartItems.AddAsync(cartItem);
        }

        await _unitOfWork.SaveChangesAsync();

        // محاسبه مجدد سبد خرید
        return await RecalculateCartAsync(userId);
    }

    /// <summary>
    /// به‌روزرسانی آیتم سبد خرید (فقط تعداد)
    /// </summary>
    public async Task<CartViewModel> UpdateCartItemAsync(int userId, UpdateCartItemDto dto)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByUserIdAsync(userId);
        if (cart == null)
            throw new InvalidOperationException("سبد خرید یافت نشد");

        var cartItem = await _unitOfWork.CartItems.GetByIdAsync(dto.CartItemId);
        if (cartItem == null || cartItem.CartId != cart.Id)
            throw new InvalidOperationException("آیتم سبد خرید یافت نشد");

        if (dto.Quantity.HasValue)
            cartItem.Quantity = dto.Quantity.Value;

        await RecalculateCartItemAsync(cartItem);
        _unitOfWork.CartItems.Update(cartItem);
        await _unitOfWork.SaveChangesAsync();

        return await RecalculateCartAsync(userId);
    }

    /// <summary>
    /// حذف آیتم از سبد خرید
    /// </summary>
    public async Task<CartViewModel> RemoveFromCartAsync(int userId, int cartItemId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByUserIdAsync(userId);
        if (cart == null)
            throw new InvalidOperationException("سبد خرید یافت نشد");

        var cartItem = await _unitOfWork.CartItems.GetByIdAsync(cartItemId);
        if (cartItem == null || cartItem.CartId != cart.Id)
            throw new InvalidOperationException("آیتم سبد خرید یافت نشد");

        cartItem.IsDeleted = true;
        cartItem.DeletedDate = DateTime.Now;
        _unitOfWork.CartItems.Update(cartItem);
        await _unitOfWork.SaveChangesAsync();

        return await RecalculateCartAsync(userId);
    }

    /// <summary>
    /// خالی کردن سبد خرید
    /// </summary>
    public async Task ClearCartAsync(int userId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByUserIdAsync(userId);
        if (cart == null)
            return;

        await _unitOfWork.CartItems.DeleteByCartIdAsync(cart.Id);
        
        cart.SubTotal = 0;
        cart.TierDiscountTotal = 0;
        cart.DiscountAmount = 0;
        cart.Total = 0;
        cart.DiscountId = null;
        cart.DiscountCode = null;
        
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync();
    }

    /// <summary>
    /// اعمال کد تخفیف
    /// </summary>
    public async Task<(bool Success, string Message, CartViewModel? Cart)> ApplyDiscountCodeAsync(int userId, string discountCode)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartWithItemsByUserIdAsync(userId);
        if (cart == null || !cart.Items.Any())
            return (false, "سبد خرید خالی است", null);

        // بررسی کد تخفیف
        var discount = await _unitOfWork.Discounts.GetByCodeAsync(discountCode);
        if (discount == null)
            return (false, "کد تخفیف یافت نشد", null);

        // بررسی اعتبار
        if (!await _unitOfWork.Discounts.IsValidAsync(discount.Id))
            return (false, "کد تخفیف معتبر نیست یا منقضی شده است", null);

        // بررسی حداقل مبلغ خرید
        if (discount.MinPurchaseAmount.HasValue && cart.SubTotal < discount.MinPurchaseAmount)
            return (false, $"حداقل مبلغ خرید برای این کد تخفیف {discount.MinPurchaseAmount:N0} تومان است", null);

        // محاسبه مبلغ تخفیف
        var discountType = await _unitOfWork.DiscountTypes.GetByIdAsync(discount.DiscountTypeId);
        decimal discountAmount = 0;

        if (discountType?.Key == "Percentage")
        {
            discountAmount = Math.Round(cart.SubTotal * discount.DiscountValue / 100, 0);
        }
        else
        {
            discountAmount = discount.DiscountValue;
        }

        // اعمال سقف تخفیف
        if (discount.MaxDiscountAmount.HasValue && discountAmount > discount.MaxDiscountAmount)
        {
            discountAmount = discount.MaxDiscountAmount.Value;
        }

        // به‌روزرسانی سبد خرید
        cart.DiscountId = discount.Id;
        cart.DiscountCode = discountCode;
        cart.DiscountAmount = discountAmount;
        cart.Total = cart.SubTotal - cart.TierDiscountTotal - discountAmount;

        if (cart.Total < 0)
            cart.Total = 0;

        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync();

        return (true, "کد تخفیف با موفقیت اعمال شد", MapToViewModel(cart));
    }

    /// <summary>
    /// حذف کد تخفیف
    /// </summary>
    public async Task<CartViewModel> RemoveDiscountCodeAsync(int userId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByUserIdAsync(userId);
        if (cart == null)
            throw new InvalidOperationException("سبد خرید یافت نشد");

        cart.DiscountId = null;
        cart.DiscountCode = null;
        cart.DiscountAmount = 0;

        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync();

        return await RecalculateCartAsync(userId);
    }

    /// <summary>
    /// دریافت تعداد آیتم‌های سبد خرید
    /// </summary>
    public async Task<int> GetCartItemCountAsync(int userId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartWithItemsByUserIdAsync(userId);
        return cart?.Items.Sum(i => i.Quantity) ?? 0;
    }

    /// <summary>
    /// محاسبه مجدد قیمت‌های سبد خرید
    /// </summary>
    public async Task<CartViewModel> RecalculateCartAsync(int userId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartWithItemsByUserIdAsync(userId);
        if (cart == null)
            throw new InvalidOperationException("سبد خرید یافت نشد");

        decimal subTotal = 0;
        decimal tierDiscountTotal = 0;

        foreach (var item in cart.Items)
        {
            await RecalculateCartItemAsync(item);
            subTotal += item.SubTotal;
            tierDiscountTotal += item.TierDiscountAmount;
            _unitOfWork.CartItems.Update(item);
        }

        cart.SubTotal = subTotal;
        cart.TierDiscountTotal = tierDiscountTotal;

        // محاسبه مجدد تخفیف کد تخفیف
        if (cart.DiscountId.HasValue)
        {
            var discount = await _unitOfWork.Discounts.GetByIdAsync(cart.DiscountId.Value);
            if (discount != null && await _unitOfWork.Discounts.IsValidAsync(discount.Id))
            {
                var discountType = await _unitOfWork.DiscountTypes.GetByIdAsync(discount.DiscountTypeId);
                if (discountType?.Key == "Percentage")
                {
                    cart.DiscountAmount = Math.Round(cart.SubTotal * discount.DiscountValue / 100, 0);
                }
                else
                {
                    cart.DiscountAmount = discount.DiscountValue;
                }

                if (discount.MaxDiscountAmount.HasValue && cart.DiscountAmount > discount.MaxDiscountAmount)
                {
                    cart.DiscountAmount = discount.MaxDiscountAmount.Value;
                }
            }
            else
            {
                // کد تخفیف نامعتبر شده
                cart.DiscountId = null;
                cart.DiscountCode = null;
                cart.DiscountAmount = 0;
            }
        }

        cart.Total = cart.SubTotal - cart.TierDiscountTotal - cart.DiscountAmount;
        if (cart.Total < 0)
            cart.Total = 0;

        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync();

        return MapToViewModel(cart);
    }

    #region Private Methods

    /// <summary>
    /// دریافت یا ایجاد سبد خرید
    /// </summary>
    private async Task<WebCart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByUserIdAsync(userId);
        if (cart != null)
            return cart;

        cart = new WebCart
        {
            UserId = userId,
            IsActive = true
        };

        await _unitOfWork.Carts.AddAsync(cart);
        await _unitOfWork.SaveChangesAsync();

        return cart;
    }

    /// <summary>
    /// محاسبه مجدد قیمت آیتم
    /// </summary>
    private async Task RecalculateCartItemAsync(WebCartItem item)
    {
        var productItem = await _unitOfWork.ProductItems.GetWithDetailsAsync(item.ProductItemId);
        if (productItem == null)
            return;

        item.UnitPrice = productItem.BasePrice ?? 0;
        item.SubTotal = item.UnitPrice * item.DurationMonths * item.Quantity;

        // محاسبه تخفیف پلکانی
        if (productItem.WebProductId > 0)
        {
            var priceResult = await _pricingService.CalculateProductItemPriceAsync(
                item.UnitPrice,
                productItem.WebProductId,
                item.DurationMonths);

            item.TierDiscountPercent = priceResult.TierDiscountPercent ?? 0;
            item.TierDiscountAmount = (priceResult.TierDiscountAmount ?? 0) * item.DurationMonths * item.Quantity;
        }

        item.Total = item.SubTotal - item.TierDiscountAmount;
    }

    /// <summary>
    /// تبدیل به ویومدل
    /// </summary>
    private CartViewModel MapToViewModel(WebCart cart)
    {
        return new CartViewModel
        {
            Id = cart.Id,
            UserId = cart.UserId,
            UserFullName = cart.User?.FullName,
            DiscountCode = cart.DiscountCode,
            DiscountAmount = cart.DiscountAmount,
            SubTotal = cart.SubTotal,
            TierDiscountTotal = cart.TierDiscountTotal,
            Total = cart.Total,
            ItemCount = cart.Items.Sum(i => i.Quantity),
            Items = cart.Items.Select(i => new CartItemViewModel
            {
                Id = i.Id,
                ProductItemId = i.ProductItemId,
                ProductTitle = i.ProductItem?.Title, // عنوان آیتم محصول
                BaseProductTitle = i.ProductItem?.WebProduct?.Title, // نام محصول پایه
                ProductTitleEn = i.ProductItem?.TitleEn,
                ProductSlug = i.ProductItem?.Slug,
                ProductImage = i.ProductItem?.ImagePath,
                ProductSKU = i.ProductItem?.SKU,
                Quantity = i.Quantity,
                DurationMonths = i.DurationMonths,
                UnitPrice = i.UnitPrice,
                SubTotal = i.SubTotal,
                TierDiscountPercent = i.TierDiscountPercent,
                TierDiscountAmount = i.TierDiscountAmount,
                Total = i.Total
            }).ToList()
        };
    }

    #endregion
}
