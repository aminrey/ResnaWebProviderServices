namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس Unit of Work
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// ریپازیتوری کاربران
    /// </summary>
    IUserRepository Users { get; }

    /// <summary>
    /// ریپازیتوری نقش‌ها
    /// </summary>
    IRoleRepository Roles { get; }

    /// <summary>
    /// ریپازیتوری لاگ‌های سیستم
    /// </summary>
    IAuditLogRepository AuditLogs { get; }

    /// <summary>
    /// ریپازیتوری پروفایل مشتریان
    /// </summary>
    IUserCustomerProfileRepository CustomerProfiles { get; }

    /// <summary>
    /// ریپازیتوری محصولات پایه
    /// </summary>
    IWebProductRepository Products { get; }

    /// <summary>
    /// ریپازیتوری آیتم‌های محصول
    /// </summary>
    IWebProductItemRepository ProductItems { get; }

    /// <summary>
    /// ریپازیتوری ویژگی‌های محصول
    /// </summary>
    IWebProductAttributeRepository ProductAttributes { get; }

    /// <summary>
    /// ریپازیتوری گزینه‌های ویژگی
    /// </summary>
    IWebProductAttributeOptionRepository ProductAttributeOptions { get; }

    /// <summary>
    /// ریپازیتوری نقشه ویژگی‌ها
    /// </summary>
    IWebProductAttributeMapRepository ProductAttributeMaps { get; }

    /// <summary>
    /// ریپازیتوری مقادیر ویژگی‌های آیتم
    /// </summary>
    IWebProductItemAttributeValueRepository ProductItemAttributeValues { get; }

    /// <summary>
    /// ریپازیتوری تصاویر محصولات
    /// </summary>
    IWebProductImageRepository ProductImages { get; }

    /// <summary>
    /// ریپازیتوری دسته‌بندی محصولات
    /// </summary>
    IWebProductCategoryRepository ProductCategories { get; }

    /// <summary>
    /// ریپازیتوری انواع تخفیف
    /// </summary>
    IWebDiscountTypeRepository DiscountTypes { get; }

    /// <summary>
    /// ریپازیتوری انواع پله تخفیف
    /// </summary>
    IWebPricingTierTypeRepository PricingTierTypes { get; }

    /// <summary>
    /// ریپازیتوری انواع محدوده تخفیف
    /// </summary>
    IWebDiscountScopeTypeRepository DiscountScopeTypes { get; }

    /// <summary>
    /// ریپازیتوری تخفیف‌های پلکانی
    /// </summary>
    IWebPricingTierRepository PricingTiers { get; }

    /// <summary>
    /// ریپازیتوری تخفیف‌های عمومی
    /// </summary>
    IWebDiscountRepository Discounts { get; }

    /// <summary>
    /// ریپازیتوری محدوده تخفیف
    /// </summary>
    IWebDiscountScopeRepository DiscountScopes { get; }

    #region سفارش و پرداخت

    /// <summary>
    /// ریپازیتوری وضعیت سفارش
    /// </summary>
    IWebOrderStatusRepository OrderStatuses { get; }

    /// <summary>
    /// ریپازیتوری وضعیت پرداخت
    /// </summary>
    IWebPaymentStatusRepository PaymentStatuses { get; }

    /// <summary>
    /// ریپازیتوری درگاه پرداخت
    /// </summary>
    IWebPaymentGatewayRepository PaymentGateways { get; }

    /// <summary>
    /// ریپازیتوری سبد خرید
    /// </summary>
    IWebCartRepository Carts { get; }

    /// <summary>
    /// ریپازیتوری آیتم سبد خرید
    /// </summary>
    IWebCartItemRepository CartItems { get; }

    /// <summary>
    /// ریپازیتوری سفارش
    /// </summary>
    IWebOrderRepository Orders { get; }

    /// <summary>
    /// ریپازیتوری آیتم سفارش
    /// </summary>
    IWebOrderItemRepository OrderItems { get; }

    /// <summary>
    /// ریپازیتوری پرداخت
    /// </summary>
    IWebPaymentRepository Payments { get; }

    /// <summary>
    /// ریپازیتوری تأییدات سفارش
    /// </summary>
    IWebOrderApprovalRepository OrderApprovals { get; }

    #endregion

    #region CloudProvider

    /// <summary>
    /// ریپازیتوری نوع CloudProvider
    /// </summary>
    IWebCloudProviderTypeRepository CloudProviderTypes { get; }

    /// <summary>
    /// ریپازیتوری CloudProvider
    /// </summary>
    IWebCloudProviderRepository CloudProviders { get; }

    /// <summary>
    /// ریپازیتوری نود CloudProvider
    /// </summary>
    IWebCloudProviderNodeRepository CloudProviderNodes { get; }

    /// <summary>
    /// ریپازیتوری اطلاعات احراز هویت CloudProvider
    /// </summary>
    IWebCloudProviderCredentialRepository CloudProviderCredentials { get; }

    /// <summary>
    /// ریپازیتوری مپینگ محصول به CloudProvider
    /// </summary>
    IWebProductItemCloudProviderRepository ProductItemCloudProviders { get; }

    #endregion

    #region سرویس

    /// <summary>
    /// ریپازیتوری وضعیت سرویس
    /// </summary>
    IWebServiceStatusRepository ServiceStatuses { get; }

    /// <summary>
    /// ریپازیتوری سرویس
    /// </summary>
    IWebServiceRepository Services { get; }

    /// <summary>
    /// ریپازیتوری اطلاعات دسترسی سرویس
    /// </summary>
    IWebServiceCredentialRepository ServiceCredentials { get; }

    /// <summary>
    /// ریپازیتوری لاگ سرویس
    /// </summary>
    IWebServiceLogRepository ServiceLogs { get; }

    /// <summary>
    /// ریپازیتوری Job های Provisioning
    /// </summary>
    IWebProvisioningJobRepository ProvisioningJobs { get; }

    #endregion

    #region تیکتینگ

    /// <summary>
    /// ریپازیتوری وضعیت تیکت
    /// </summary>
    IWebTicketStatusRepository TicketStatuses { get; }

    /// <summary>
    /// ریپازیتوری اولویت تیکت
    /// </summary>
    IWebTicketPriorityRepository TicketPriorities { get; }

    /// <summary>
    /// ریپازیتوری دسته‌بندی تیکت
    /// </summary>
    IWebTicketCategoryRepository TicketCategories { get; }

    /// <summary>
    /// ریپازیتوری تنظیمات تیکت
    /// </summary>
    IWebTicketSettingsRepository TicketSettings { get; }

    /// <summary>
    /// ریپازیتوری تیکت
    /// </summary>
    IWebTicketRepository Tickets { get; }

    /// <summary>
    /// ریپازیتوری پیام تیکت
    /// </summary>
    IWebTicketMessageRepository TicketMessages { get; }

    /// <summary>
    /// ریپازیتوری فایل ضمیمه تیکت
    /// </summary>
    IWebTicketAttachmentRepository TicketAttachments { get; }

    /// <summary>
    /// ریپازیتوری تاریخچه ارجاع تیکت
    /// </summary>
    IWebTicketAssignmentHistoryRepository TicketAssignmentHistory { get; }

    #endregion

    /// <summary>
    /// ذخیره تغییرات
    /// </summary>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// شروع Transaction
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Commit کردن Transaction
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// Rollback کردن Transaction
    /// </summary>
    Task RollbackTransactionAsync();
}
