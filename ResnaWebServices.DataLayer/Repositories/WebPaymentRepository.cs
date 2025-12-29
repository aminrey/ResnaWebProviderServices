using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری پرداخت
/// </summary>
public class WebPaymentRepository : GenericRepository<WebPayment>, IWebPaymentRepository
{
    public WebPaymentRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت پرداخت با کد پیگیری
    /// </summary>
    public async Task<WebPayment?> GetByTrackingCodeAsync(string trackingCode)
    {
        return await _context.Set<WebPayment>()
            .Include(p => p.Order)
            .Include(p => p.Gateway)
            .Include(p => p.Status)
            .FirstOrDefaultAsync(p => p.TrackingCode == trackingCode && !p.IsDeleted);
    }

    /// <summary>
    /// دریافت پرداخت‌های سفارش
    /// </summary>
    public async Task<IEnumerable<WebPayment>> GetByOrderIdAsync(int orderId)
    {
        return await _context.Set<WebPayment>()
            .Include(p => p.Gateway)
            .Include(p => p.Status)
            .Where(p => p.OrderId == orderId && !p.IsDeleted)
            .OrderByDescending(p => p.RequestDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت پرداخت با جزئیات
    /// </summary>
    public async Task<WebPayment?> GetWithDetailsAsync(int paymentId)
    {
        return await _context.Set<WebPayment>()
            .Include(p => p.Order)
                .ThenInclude(o => o!.User)
            .Include(p => p.Gateway)
            .Include(p => p.Status)
            .FirstOrDefaultAsync(p => p.Id == paymentId && !p.IsDeleted);
    }

    /// <summary>
    /// دریافت پرداخت موفق سفارش
    /// </summary>
    public async Task<WebPayment?> GetSuccessfulPaymentByOrderIdAsync(int orderId)
    {
        return await _context.Set<WebPayment>()
            .Include(p => p.Gateway)
            .Include(p => p.Status)
            .FirstOrDefaultAsync(p => p.OrderId == orderId 
                && p.Status != null 
                && p.Status.Key == PaymentStatusKeys.Success 
                && !p.IsDeleted);
    }

    /// <summary>
    /// تولید کد پیگیری یکتا
    /// </summary>
    public async Task<string> GenerateTrackingCodeAsync()
    {
        var date = DateTime.Now.ToString("yyyyMMdd");
        var random = new Random();
        string trackingCode;

        do
        {
            var randomPart = random.Next(100000, 999999);
            trackingCode = $"PAY-{date}-{randomPart}";
        }
        while (await _context.Set<WebPayment>().AnyAsync(p => p.TrackingCode == trackingCode));

        return trackingCode;
    }

    /// <summary>
    /// بررسی وجود پرداخت برای درگاه
    /// </summary>
    public async Task<bool> HasPaymentsByGatewayAsync(int gatewayId)
    {
        return await _context.Set<WebPayment>()
            .AnyAsync(p => p.GatewayId == gatewayId && !p.IsDeleted);
    }

    /// <summary>
    /// دریافت پرداخت با شناسه تراکنش درگاه
    /// </summary>
    public async Task<WebPayment?> GetByAuthorityAsync(string authority)
    {
        return await _context.Set<WebPayment>()
            .Include(p => p.Order)
            .Include(p => p.Gateway)
            .Include(p => p.Status)
            .FirstOrDefaultAsync(p => p.GatewayTransactionId == authority && !p.IsDeleted);
    }
}
