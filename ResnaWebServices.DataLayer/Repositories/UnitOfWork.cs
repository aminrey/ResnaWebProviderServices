using Microsoft.EntityFrameworkCore.Storage;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// پیاده‌سازی Unit of Work
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    // Private nullable fields for lazy initialization
    private IUserRepository? _users;
    private IRoleRepository? _roles;
    private IAuditLogRepository? _auditLogs;
    private IUserCustomerProfileRepository? _customerProfiles;
    private IWebProductRepository? _products;
    private IWebProductItemRepository? _productItems;
    private IWebProductAttributeRepository? _productAttributes;
    private IWebProductAttributeOptionRepository? _productAttributeOptions;
    private IWebProductAttributeMapRepository? _productAttributeMaps;
    private IWebProductItemAttributeValueRepository? _productItemAttributeValues;
    private IWebProductImageRepository? _productImages;
    private IWebProductCategoryRepository? _productCategories;
    private IWebDiscountTypeRepository? _discountTypes;
    private IWebPricingTierTypeRepository? _pricingTierTypes;
    private IWebDiscountScopeTypeRepository? _discountScopeTypes;
    private IWebPricingTierRepository? _pricingTiers;
    private IWebDiscountRepository? _discounts;
    private IWebDiscountScopeRepository? _discountScopes;

    // سفارش و پرداخت
    private IWebOrderStatusRepository? _orderStatuses;
    private IWebPaymentStatusRepository? _paymentStatuses;
    private IWebPaymentGatewayRepository? _paymentGateways;
    private IWebCartRepository? _carts;
    private IWebCartItemRepository? _cartItems;
    private IWebOrderRepository? _orders;
    private IWebOrderItemRepository? _orderItems;
    private IWebPaymentRepository? _payments;
    private IWebOrderApprovalRepository? _orderApprovals;

    // پنل سرویس
    private IWebServicePanelTypeRepository? _servicePanelTypes;
    private IWebServicePanelRepository? _servicePanels;
    private IWebServicePanelNodeRepository? _servicePanelNodes;
    private IWebServicePanelCredentialRepository? _servicePanelCredentials;
    private IWebProductItemServicePanelRepository? _productItemServicePanels;

    // سرویس
    private IWebServiceStatusRepository? _serviceStatuses;
    private IWebServiceRepository? _services;
    private IWebServiceCredentialRepository? _serviceCredentials;
    private IWebServiceLogRepository? _serviceLogs;
    private IWebProvisioningJobRepository? _provisioningJobs;

    // تیکتینگ
    private IWebTicketStatusRepository? _ticketStatuses;
    private IWebTicketPriorityRepository? _ticketPriorities;
    private IWebTicketCategoryRepository? _ticketCategories;
    private IWebTicketSettingsRepository? _ticketSettings;
    private IWebTicketRepository? _tickets;
    private IWebTicketMessageRepository? _ticketMessages;
    private IWebTicketAttachmentRepository? _ticketAttachments;
    private IWebTicketAssignmentHistoryRepository? _ticketAssignmentHistory;

    // پشتیبان‌گیری
    private IWebBackupFolderRepository? _backupFolders;
    private IWebBackupSettingsRepository? _backupSettings;
    private IWebBackupScheduleRepository? _backupSchedules;
    private IWebBackupHistoryRepository? _backupHistory;

    // Properties with lazy loading using null-coalescing assignment operator
    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IRoleRepository Roles => _roles ??= new RoleRepository(_context);
    public IAuditLogRepository AuditLogs => _auditLogs ??= new AuditLogRepository(_context);
    public IUserCustomerProfileRepository CustomerProfiles => _customerProfiles ??= new UserCustomerProfileRepository(_context);
    public IWebProductRepository Products => _products ??= new WebProductRepository(_context);
    public IWebProductItemRepository ProductItems => _productItems ??= new WebProductItemRepository(_context);
    public IWebProductAttributeRepository ProductAttributes => _productAttributes ??= new WebProductAttributeRepository(_context);
    public IWebProductAttributeOptionRepository ProductAttributeOptions => _productAttributeOptions ??= new WebProductAttributeOptionRepository(_context);
    public IWebProductAttributeMapRepository ProductAttributeMaps => _productAttributeMaps ??= new WebProductAttributeMapRepository(_context);
    public IWebProductItemAttributeValueRepository ProductItemAttributeValues => _productItemAttributeValues ??= new WebProductItemAttributeValueRepository(_context);
    public IWebProductImageRepository ProductImages => _productImages ??= new WebProductImageRepository(_context);
    public IWebProductCategoryRepository ProductCategories => _productCategories ??= new WebProductCategoryRepository(_context);
    public IWebDiscountTypeRepository DiscountTypes => _discountTypes ??= new WebDiscountTypeRepository(_context);
    public IWebPricingTierTypeRepository PricingTierTypes => _pricingTierTypes ??= new WebPricingTierTypeRepository(_context);
    public IWebDiscountScopeTypeRepository DiscountScopeTypes => _discountScopeTypes ??= new WebDiscountScopeTypeRepository(_context);
    public IWebPricingTierRepository PricingTiers => _pricingTiers ??= new WebPricingTierRepository(_context);
    public IWebDiscountRepository Discounts => _discounts ??= new WebDiscountRepository(_context);
    public IWebDiscountScopeRepository DiscountScopes => _discountScopes ??= new WebDiscountScopeRepository(_context);

    // سفارش و پرداخت
    public IWebOrderStatusRepository OrderStatuses => _orderStatuses ??= new WebOrderStatusRepository(_context);
    public IWebPaymentStatusRepository PaymentStatuses => _paymentStatuses ??= new WebPaymentStatusRepository(_context);
    public IWebPaymentGatewayRepository PaymentGateways => _paymentGateways ??= new WebPaymentGatewayRepository(_context);
    public IWebCartRepository Carts => _carts ??= new WebCartRepository(_context);
    public IWebCartItemRepository CartItems => _cartItems ??= new WebCartItemRepository(_context);
    public IWebOrderRepository Orders => _orders ??= new WebOrderRepository(_context);
    public IWebOrderItemRepository OrderItems => _orderItems ??= new WebOrderItemRepository(_context);
    public IWebPaymentRepository Payments => _payments ??= new WebPaymentRepository(_context);
    public IWebOrderApprovalRepository OrderApprovals => _orderApprovals ??= new WebOrderApprovalRepository(_context);

    // پنل سرویس
    public IWebServicePanelTypeRepository ServicePanelTypes => _servicePanelTypes ??= new WebServicePanelTypeRepository(_context);
    public IWebServicePanelRepository ServicePanels => _servicePanels ??= new WebServicePanelRepository(_context);
    public IWebServicePanelNodeRepository ServicePanelNodes => _servicePanelNodes ??= new WebServicePanelNodeRepository(_context);
    public IWebServicePanelCredentialRepository ServicePanelCredentials => _servicePanelCredentials ??= new WebServicePanelCredentialRepository(_context);
    public IWebProductItemServicePanelRepository ProductItemServicePanels => _productItemServicePanels ??= new WebProductItemServicePanelRepository(_context);

    // سرویس
    public IWebServiceStatusRepository ServiceStatuses => _serviceStatuses ??= new WebServiceStatusRepository(_context);
    public IWebServiceRepository Services => _services ??= new WebServiceRepository(_context);
    public IWebServiceCredentialRepository ServiceCredentials => _serviceCredentials ??= new WebServiceCredentialRepository(_context);
    public IWebServiceLogRepository ServiceLogs => _serviceLogs ??= new WebServiceLogRepository(_context);
    public IWebProvisioningJobRepository ProvisioningJobs => _provisioningJobs ??= new WebProvisioningJobRepository(_context);

    // تیکتینگ
    public IWebTicketStatusRepository TicketStatuses => _ticketStatuses ??= new WebTicketStatusRepository(_context);
    public IWebTicketPriorityRepository TicketPriorities => _ticketPriorities ??= new WebTicketPriorityRepository(_context);
    public IWebTicketCategoryRepository TicketCategories => _ticketCategories ??= new WebTicketCategoryRepository(_context);
    public IWebTicketSettingsRepository TicketSettings => _ticketSettings ??= new WebTicketSettingsRepository(_context);
    public IWebTicketRepository Tickets => _tickets ??= new WebTicketRepository(_context);
    public IWebTicketMessageRepository TicketMessages => _ticketMessages ??= new WebTicketMessageRepository(_context);
    public IWebTicketAttachmentRepository TicketAttachments => _ticketAttachments ??= new WebTicketAttachmentRepository(_context);
    public IWebTicketAssignmentHistoryRepository TicketAssignmentHistory => _ticketAssignmentHistory ??= new WebTicketAssignmentHistoryRepository(_context);

    // پشتیبان‌گیری
    public IWebBackupFolderRepository BackupFolders => _backupFolders ??= new WebBackupFolderRepository(_context);
    public IWebBackupSettingsRepository BackupSettings => _backupSettings ??= new WebBackupSettingsRepository(_context);
    public IWebBackupScheduleRepository BackupSchedules => _backupSchedules ??= new WebBackupScheduleRepository(_context);
    public IWebBackupHistoryRepository BackupHistory => _backupHistory ??= new WebBackupHistoryRepository(_context);

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        // Repositories will be initialized lazily when accessed
    }


    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
