using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Entities.Backup;
using ResnaWebServices.DataLayer.Entities.Ticketing;

namespace ResnaWebServices.DataLayer.Context;

/// <summary>
/// DbContext اصلی برنامه
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// جدول کاربران
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// جدول نقش‌ها
    /// </summary>
    public DbSet<Role> Roles { get; set; }

    /// <summary>
    /// جدول رابطه کاربر و نقش
    /// </summary>
    public DbSet<UserRole> UserRoles { get; set; }

    /// <summary>
    /// جدول لاگ فعالیت‌های کاربران
    /// </summary>
    public DbSet<AuditLog> AuditLogs { get; set; }

    /// <summary>
    /// جدول اطلاعات تکمیلی مشتریان
    /// </summary>
    public DbSet<UserCustomerProfile> UserCustomerProfiles { get; set; }

    /// <summary>
    /// جدول محصولات پایه
    /// </summary>
    public DbSet<WebProduct> WebProducts { get; set; }

    /// <summary>
    /// جدول آیتم‌های محصول
    /// </summary>
    public DbSet<WebProductItem> WebProductItems { get; set; }

    /// <summary>
    /// جدول ویژگی‌های محصول
    /// </summary>
    public DbSet<WebProductAttribute> WebProductAttributes { get; set; }

    /// <summary>
    /// جدول گزینه‌های ویژگی
    /// </summary>
    public DbSet<WebProductAttributeOption> WebProductAttributeOptions { get; set; }

    /// <summary>
    /// جدول نقشه ویژگی‌ها به محصولات
    /// </summary>
    public DbSet<WebProductAttributeMap> WebProductAttributeMaps { get; set; }

    /// <summary>
    /// جدول مقادیر ویژگی‌های آیتم محصول
    /// </summary>
    public DbSet<WebProductItemAttributeValue> WebProductItemAttributeValues { get; set; }

    /// <summary>
    /// جدول تصاویر محصولات
    /// </summary>
    public DbSet<WebProductImage> WebProductImages { get; set; }

    /// <summary>
    /// جدول دسته‌بندی محصولات
    /// </summary>
    public DbSet<WebProductCategory> WebProductCategories { get; set; }

    /// <summary>
    /// جدول انواع تخفیف
    /// </summary>
    public DbSet<WebDiscountType> WebDiscountTypes { get; set; }

    /// <summary>
    /// جدول انواع پله تخفیف
    /// </summary>
    public DbSet<WebPricingTierType> WebPricingTierTypes { get; set; }

    /// <summary>
    /// جدول انواع محدوده تخفیف
    /// </summary>
    public DbSet<WebDiscountScopeType> WebDiscountScopeTypes { get; set; }


    /// <summary>
    /// جدول تخفیف‌های پلکانی
    /// </summary>
    public DbSet<WebPricingTier> WebPricingTiers { get; set; }

    /// <summary>
    /// جدول تخفیف‌های عمومی
    /// </summary>
    public DbSet<WebDiscount> WebDiscounts { get; set; }

    /// <summary>
    /// جدول محدوده اعمال تخفیف
    /// </summary>
    public DbSet<WebDiscountScope> WebDiscountScopes { get; set; }

    #region سفارش و پرداخت

    /// <summary>
    /// جدول وضعیت سفارش
    /// </summary>
    public DbSet<WebOrderStatus> WebOrderStatuses { get; set; }

    /// <summary>
    /// جدول وضعیت پرداخت
    /// </summary>
    public DbSet<WebPaymentStatus> WebPaymentStatuses { get; set; }

    /// <summary>
    /// جدول درگاه پرداخت
    /// </summary>
    public DbSet<WebPaymentGateway> WebPaymentGateways { get; set; }

    /// <summary>
    /// جدول سبد خرید
    /// </summary>
    public DbSet<WebCart> WebCarts { get; set; }

    /// <summary>
    /// جدول آیتم سبد خرید
    /// </summary>
    public DbSet<WebCartItem> WebCartItems { get; set; }

    /// <summary>
    /// جدول سفارش
    /// </summary>
    public DbSet<WebOrder> WebOrders { get; set; }

    /// <summary>
    /// جدول آیتم سفارش
    /// </summary>
    public DbSet<WebOrderItem> WebOrderItems { get; set; }

    /// <summary>
    /// جدول پرداخت
    /// </summary>
    public DbSet<WebPayment> WebPayments { get; set; }

    #endregion

    #region پنل سرویس

    /// <summary>
    /// جدول نوع پنل سرویس
    /// </summary>
    public DbSet<WebServicePanelType> WebServicePanelTypes { get; set; }

    /// <summary>
    /// جدول پنل سرویس
    /// </summary>
    public DbSet<WebServicePanel> WebServicePanels { get; set; }

    /// <summary>
    /// جدول نود پنل سرویس
    /// </summary>
    public DbSet<WebServicePanelNode> WebServicePanelNodes { get; set; }

    /// <summary>
    /// جدول اطلاعات احراز هویت پنل سرویس
    /// </summary>
    public DbSet<WebServicePanelCredential> WebServicePanelCredentials { get; set; }

    /// <summary>
    /// جدول مپینگ محصول به پنل سرویس
    /// </summary>
    public DbSet<WebProductItemServicePanel> WebProductItemServicePanels { get; set; }

    #endregion

    #region سرویس

    /// <summary>
    /// جدول وضعیت سرویس
    /// </summary>
    public DbSet<WebServiceStatus> WebServiceStatuses { get; set; }

    /// <summary>
    /// جدول سرویس
    /// </summary>
    public DbSet<WebService> WebServices { get; set; }

    /// <summary>
    /// جدول اطلاعات دسترسی سرویس
    /// </summary>
    public DbSet<WebServiceCredential> WebServiceCredentials { get; set; }

    /// <summary>
    /// جدول لاگ سرویس
    /// </summary>
    public DbSet<WebServiceLog> WebServiceLogs { get; set; }

    /// <summary>
    /// جدول Job های Provisioning
    /// </summary>
    public DbSet<WebProvisioningJob> WebProvisioningJobs { get; set; }

    /// <summary>
    /// جدول تأییدات سفارش
    /// </summary>
    public DbSet<WebOrderApproval> WebOrderApprovals { get; set; }

    #endregion

    #region تیکتینگ

    /// <summary>
    /// جدول وضعیت تیکت
    /// </summary>
    public DbSet<WebTicketStatus> WebTicketStatuses { get; set; }

    /// <summary>
    /// جدول اولویت تیکت
    /// </summary>
    public DbSet<WebTicketPriority> WebTicketPriorities { get; set; }

    /// <summary>
    /// جدول دسته‌بندی تیکت
    /// </summary>
    public DbSet<WebTicketCategory> WebTicketCategories { get; set; }

    /// <summary>
    /// جدول تنظیمات تیکت
    /// </summary>
    public DbSet<WebTicketSettings> WebTicketSettings { get; set; }

    /// <summary>
    /// جدول تیکت
    /// </summary>
    public DbSet<WebTicket> WebTickets { get; set; }

    /// <summary>
    /// جدول پیام تیکت
    /// </summary>
    public DbSet<WebTicketMessage> WebTicketMessages { get; set; }

    /// <summary>
    /// جدول فایل ضمیمه تیکت
    /// </summary>
    public DbSet<WebTicketAttachment> WebTicketAttachments { get; set; }

    /// <summary>
    /// جدول تاریخچه ارجاع تیکت
    /// </summary>
    public DbSet<WebTicketAssignmentHistory> WebTicketAssignmentHistories { get; set; }

    #endregion

    #region پشتیبان‌گیری

    /// <summary>
    /// جدول پوشه‌های پشتیبان‌گیری
    /// </summary>
    public DbSet<WebBackupFolder> WebBackupFolders { get; set; }

    /// <summary>
    /// جدول تنظیمات پشتیبان‌گیری
    /// </summary>
    public DbSet<WebBackupSettings> WebBackupSettings { get; set; }

    /// <summary>
    /// جدول زمان‌بندی پشتیبان‌گیری
    /// </summary>
    public DbSet<WebBackupSchedule> WebBackupSchedules { get; set; }

    /// <summary>
    /// جدول تاریخچه پشتیبان‌گیری
    /// </summary>
    public DbSet<WebBackupHistory> WebBackupHistories { get; set; }

    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // تنظیمات User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات Role
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);

            entity.HasIndex(e => e.Name).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات UserRole (Many-to-Many)
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات AuditLog
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).HasMaxLength(50);
            entity.Property(e => e.EntityName).HasMaxLength(100);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.RequestUrl).HasMaxLength(500);
            entity.Property(e => e.HttpMethod).HasMaxLength(10);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.CreatedDate);
            entity.HasIndex(e => e.LogType);

            // لاگ‌ها حذف نمی‌شوند (بدون Query Filter)
        });

        // تنظیمات UserCustomerProfile
        modelBuilder.Entity<UserCustomerProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NationalCode).HasMaxLength(10);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Province).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(10);
            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.Property(e => e.CompanyRegistrationNumber).HasMaxLength(50);
            entity.Property(e => e.EconomicCode).HasMaxLength(50);

            entity.HasOne(e => e.User)
                .WithOne(u => u.CustomerProfile)
                .HasForeignKey<UserCustomerProfile>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasIndex(e => e.NationalCode);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProduct
        modelBuilder.Entity<WebProduct>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.TitleEn).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ImagePath).HasMaxLength(500);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.DisplayOrder);
            entity.HasIndex(e => e.IsActive);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProductItem
        modelBuilder.Entity<WebProductItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
            entity.Property(e => e.TitleEn).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(300);
            entity.Property(e => e.SKU).HasMaxLength(50);
            entity.Property(e => e.Currency).HasMaxLength(10);
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.BasePrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TierDiscountPercent).HasColumnType("decimal(5,2)");
            entity.Property(e => e.TierDiscountAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.WebProduct)
                .WithMany(p => p.ProductItems)
                .HasForeignKey(e => e.WebProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.SKU);
            entity.HasIndex(e => e.WebProductId);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.IsFeatured);
            entity.HasIndex(e => e.DisplayOrder);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProductAttribute
        modelBuilder.Entity<WebProductAttribute>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameEn).IsRequired().HasMaxLength(100);

            entity.HasIndex(e => e.DisplayOrder);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProductAttributeOption
        modelBuilder.Entity<WebProductAttributeOption>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Value).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ValueEn).IsRequired().HasMaxLength(200);

            entity.HasOne(e => e.Attribute)
                .WithMany(a => a.Options)
                .HasForeignKey(e => e.AttributeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.AttributeId);
            entity.HasIndex(e => e.DisplayOrder);
            entity.HasIndex(e => e.IsActive);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProductAttributeMap
        modelBuilder.Entity<WebProductAttributeMap>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.WebProduct)
                .WithMany(p => p.AttributeMaps)
                .HasForeignKey(e => e.WebProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Attribute)
                .WithMany(a => a.AttributeMaps)
                .HasForeignKey(e => e.AttributeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.WebProductId, e.AttributeId }).IsUnique();
            entity.HasIndex(e => e.DisplayOrder);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProductItemAttributeValue
        modelBuilder.Entity<WebProductItemAttributeValue>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CustomValue).HasMaxLength(500);

            entity.HasOne(e => e.ProductItem)
                .WithMany(pi => pi.AttributeValues)
                .HasForeignKey(e => e.ProductItemId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Attribute)
                .WithMany()
                .HasForeignKey(e => e.AttributeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Option)
                .WithMany()
                .HasForeignKey(e => e.OptionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.ProductItemId);
            entity.HasIndex(e => e.AttributeId);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProductImage
        modelBuilder.Entity<WebProductImage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ImagePath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ImageTitle).HasMaxLength(200);

            entity.HasOne(e => e.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ProductItem)
                .WithMany(pi => pi.Images)
                .HasForeignKey(e => e.ProductItemId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.ProductId);
            entity.HasIndex(e => e.ProductItemId);
            entity.HasIndex(e => e.IsPrimary);
            entity.HasIndex(e => e.DisplayOrder);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProductCategory
        modelBuilder.Entity<WebProductCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.NameEn).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ImagePath).HasMaxLength(500);

            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.ParentId);
            entity.HasIndex(e => e.DisplayOrder);
            entity.HasIndex(e => e.IsActive);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebDiscountType
        modelBuilder.Entity<WebDiscountType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameEn).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebPricingTierType
        modelBuilder.Entity<WebPricingTierType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameEn).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebDiscountScopeType
        modelBuilder.Entity<WebDiscountScopeType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameEn).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebPricingTier
        modelBuilder.Entity<WebPricingTier>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.NameEn).IsRequired().HasMaxLength(200);
            entity.Property(e => e.DiscountValue).HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.WebProduct)
                .WithMany(p => p.PricingTiers)
                .HasForeignKey(e => e.WebProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.PricingTiers)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.TierType)
                .WithMany(t => t.PricingTiers)
                .HasForeignKey(e => e.TierTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DiscountType)
                .WithMany(t => t.PricingTiers)
                .HasForeignKey(e => e.DiscountTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.WebProductId);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.Priority);
            entity.HasIndex(e => e.IsActive);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebDiscount
        modelBuilder.Entity<WebDiscount>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.NameEn).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.DiscountValue).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MinPurchaseAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MaxDiscountAmount).HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.DiscountType)
                .WithMany(t => t.Discounts)
                .HasForeignKey(e => e.DiscountTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Code).IsUnique().HasFilter("[Code] IS NOT NULL");
            entity.HasIndex(e => e.StartDate);
            entity.HasIndex(e => e.EndDate);
            entity.HasIndex(e => e.Priority);
            entity.HasIndex(e => e.IsActive);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebDiscountScope
        modelBuilder.Entity<WebDiscountScope>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Discount)
                .WithMany(d => d.Scopes)
                .HasForeignKey(e => e.DiscountId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ScopeType)
                .WithMany(t => t.DiscountScopes)
                .HasForeignKey(e => e.ScopeTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.DiscountId);
            entity.HasIndex(e => e.ScopeTypeId);
            entity.HasIndex(e => e.EntityId);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebOrderApproval
        modelBuilder.Entity<WebOrderApproval>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Order)
                .WithMany(o => o.Approvals)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ActionByUser)
                .WithMany()
                .HasForeignKey(e => e.ActionByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.OrderId);
            entity.HasIndex(e => e.Step);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => new { e.OrderId, e.Step }).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Seed Data - نقش‌های پیش‌فرض
        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = 1,
                Name = "SuperAdmin",
                DisplayName = "مدیر ارشد",
                Description = "دسترسی کامل به سیستم",
                IsSystemRole = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new Role
            {
                Id = 2,
                Name = "Admin",
                DisplayName = "مدیر",
                Description = "مدیریت سیستم",
                IsSystemRole = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new Role
            {
                Id = 3,
                Name = "Manager",
                DisplayName = "مدیر محتوا",
                Description = "مدیریت محتوا",
                IsSystemRole = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new Role
            {
                Id = 4,
                Name = "User",
                DisplayName = "کاربر",
                Description = "کاربر عادی",
                IsSystemRole = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        // Seed Data - انواع تخفیف
        modelBuilder.Entity<WebDiscountType>().HasData(
            new WebDiscountType
            {
                Id = 1,
                Name = "درصدی",
                NameEn = "Percentage",
                Key = "Percentage",
                Description = "تخفیف به صورت درصد از قیمت",
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebDiscountType
            {
                Id = 2,
                Name = "مبلغی",
                NameEn = "Fixed Amount",
                Key = "FixedAmount",
                Description = "تخفیف به صورت مبلغ ثابت",
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        // Seed Data - انواع پله تخفیف
        modelBuilder.Entity<WebPricingTierType>().HasData(
            new WebPricingTierType
            {
                Id = 1,
                Name = "مدت زمان",
                NameEn = "Duration",
                Key = "Duration",
                Description = "تخفیف بر اساس مدت زمان خرید (ماهانه)",
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebPricingTierType
            {
                Id = 2,
                Name = "تعداد",
                NameEn = "Quantity",
                Key = "Quantity",
                Description = "تخفیف بر اساس تعداد خرید",
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        // Seed Data - انواع محدوده تخفیف
        modelBuilder.Entity<WebDiscountScopeType>().HasData(
            new WebDiscountScopeType
            {
                Id = 1,
                Name = "همه محصولات",
                NameEn = "All Products",
                Key = "AllProducts",
                Description = "تخفیف برای تمام محصولات اعمال می‌شود",
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebDiscountScopeType
            {
                Id = 2,
                Name = "دسته‌بندی",
                NameEn = "Category",
                Key = "Category",
                Description = "تخفیف برای محصولات یک دسته‌بندی خاص",
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebDiscountScopeType
            {
                Id = 3,
                Name = "محصول پایه",
                NameEn = "Product",
                Key = "Product",
                Description = "تخفیف برای یک محصول پایه خاص",
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebDiscountScopeType
            {
                Id = 4,
                Name = "آیتم محصول",
                NameEn = "Product Item",
                Key = "ProductItem",
                Description = "تخفیف برای یک آیتم محصول خاص",
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        #region تنظیمات سفارش و پرداخت

        // تنظیمات WebOrderStatus
        modelBuilder.Entity<WebOrderStatus>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ColorClass).HasMaxLength(50);
            entity.Property(e => e.IconClass).HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebPaymentStatus
        modelBuilder.Entity<WebPaymentStatus>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ColorClass).HasMaxLength(50);
            entity.Property(e => e.IconClass).HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebPaymentGateway
        modelBuilder.Entity<WebPaymentGateway>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);
            entity.Property(e => e.MerchantId).HasMaxLength(200);
            entity.Property(e => e.ApiUrl).HasMaxLength(500);
            entity.Property(e => e.CallbackUrl).HasMaxLength(500);
            entity.Property(e => e.LogoPath).HasMaxLength(500);
            entity.Property(e => e.MinAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MaxAmount).HasColumnType("decimal(18,2)");

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebCart
        modelBuilder.Entity<WebCart>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DiscountCode).HasMaxLength(50);
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TierDiscountTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Discount)
                .WithMany()
                .HasForeignKey(e => e.DiscountId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.IsActive);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebCartItem
        modelBuilder.Entity<WebCartItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TierDiscountPercent).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TierDiscountAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(e => e.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ProductItem)
                .WithMany()
                .HasForeignKey(e => e.ProductItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.CartId);
            entity.HasIndex(e => e.ProductItemId);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebOrder
        modelBuilder.Entity<WebOrder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DiscountCode).HasMaxLength(50);
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TierDiscountTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Currency).HasMaxLength(20);
            entity.Property(e => e.CustomerIp).HasMaxLength(50);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Status)
                .WithMany(s => s.Orders)
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Discount)
                .WithMany()
                .HasForeignKey(e => e.DiscountId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ConfirmedByUser)
                .WithMany()
                .HasForeignKey(e => e.ConfirmedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.StatusId);
            entity.HasIndex(e => e.CreatedDate);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebOrderItem
        modelBuilder.Entity<WebOrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductTitle).IsRequired().HasMaxLength(300);
            entity.Property(e => e.ProductTitleEn).HasMaxLength(300);
            entity.Property(e => e.ProductSKU).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TierDiscountPercent).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TierDiscountAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ProductItem)
                .WithMany()
                .HasForeignKey(e => e.ProductItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.OrderId);
            entity.HasIndex(e => e.ProductItemId);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebPayment
        modelBuilder.Entity<WebPayment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TrackingCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Currency).HasMaxLength(20);
            entity.Property(e => e.GatewayTransactionId).HasMaxLength(100);
            entity.Property(e => e.ReferenceId).HasMaxLength(100);
            entity.Property(e => e.CardNumber).HasMaxLength(20);
            entity.Property(e => e.GatewayResponseCode).HasMaxLength(50);
            entity.Property(e => e.GatewayResponseMessage).HasMaxLength(500);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);

            entity.HasOne(e => e.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Gateway)
                .WithMany(g => g.Payments)
                .HasForeignKey(e => e.GatewayId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Status)
                .WithMany(s => s.Payments)
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.TrackingCode).IsUnique();
            entity.HasIndex(e => e.OrderId);
            entity.HasIndex(e => e.GatewayId);
            entity.HasIndex(e => e.StatusId);
            entity.HasIndex(e => e.RequestDate);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        #endregion

        #region Seed Data سفارش و پرداخت

        // Seed Data - وضعیت‌های سفارش
        modelBuilder.Entity<WebOrderStatus>().HasData(
            new WebOrderStatus
            {
                Id = 1,
                Name = "Pending",
                DisplayName = "در انتظار پرداخت",
                Key = OrderStatusKeys.Pending,
                Description = "سفارش ایجاد شده و در انتظار پرداخت است",
                ColorClass = "warning",
                IconClass = "fa-clock",
                DisplayOrder = 1,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebOrderStatus
            {
                Id = 2,
                Name = "Paid",
                DisplayName = "پرداخت شده",
                Key = OrderStatusKeys.Paid,
                Description = "پرداخت انجام شده و در انتظار تأیید ادمین است",
                ColorClass = "info",
                IconClass = "fa-credit-card",
                DisplayOrder = 2,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebOrderStatus
            {
                Id = 3,
                Name = "Confirmed",
                DisplayName = "تأیید شده",
                Key = OrderStatusKeys.Confirmed,
                Description = "سفارش توسط ادمین تأیید شده است",
                ColorClass = "primary",
                IconClass = "fa-check-circle",
                DisplayOrder = 3,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebOrderStatus
            {
                Id = 4,
                Name = "Active",
                DisplayName = "فعال",
                Key = OrderStatusKeys.Active,
                Description = "سرویس فعال و در حال استفاده است",
                ColorClass = "success",
                IconClass = "fa-play-circle",
                DisplayOrder = 4,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebOrderStatus
            {
                Id = 5,
                Name = "Expired",
                DisplayName = "منقضی شده",
                Key = OrderStatusKeys.Expired,
                Description = "سرویس منقضی شده است",
                ColorClass = "secondary",
                IconClass = "fa-calendar-times",
                DisplayOrder = 5,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebOrderStatus
            {
                Id = 6,
                Name = "Cancelled",
                DisplayName = "لغو شده",
                Key = OrderStatusKeys.Cancelled,
                Description = "سفارش لغو شده است",
                ColorClass = "danger",
                IconClass = "fa-times-circle",
                DisplayOrder = 6,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebOrderStatus
            {
                Id = 7,
                Name = "Refunded",
                DisplayName = "مرجوع شده",
                Key = OrderStatusKeys.Refunded,
                Description = "وجه سفارش بازگردانده شده است",
                ColorClass = "dark",
                IconClass = "fa-undo",
                DisplayOrder = 7,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        // Seed Data - وضعیت‌های پرداخت
        modelBuilder.Entity<WebPaymentStatus>().HasData(
            new WebPaymentStatus
            {
                Id = 1,
                Name = "Pending",
                DisplayName = "در انتظار پرداخت",
                Key = PaymentStatusKeys.Pending,
                Description = "درخواست پرداخت ایجاد شده است",
                ColorClass = "warning",
                IconClass = "fa-clock",
                DisplayOrder = 1,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebPaymentStatus
            {
                Id = 2,
                Name = "Success",
                DisplayName = "موفق",
                Key = PaymentStatusKeys.Success,
                Description = "پرداخت با موفقیت انجام شد",
                ColorClass = "success",
                IconClass = "fa-check-circle",
                DisplayOrder = 2,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebPaymentStatus
            {
                Id = 3,
                Name = "Failed",
                DisplayName = "ناموفق",
                Key = PaymentStatusKeys.Failed,
                Description = "پرداخت ناموفق بود",
                ColorClass = "danger",
                IconClass = "fa-times-circle",
                DisplayOrder = 3,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebPaymentStatus
            {
                Id = 4,
                Name = "Cancelled",
                DisplayName = "لغو شده",
                Key = PaymentStatusKeys.Cancelled,
                Description = "پرداخت توسط کاربر لغو شد",
                ColorClass = "secondary",
                IconClass = "fa-ban",
                DisplayOrder = 4,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebPaymentStatus
            {
                Id = 5,
                Name = "Refunded",
                DisplayName = "مرجوع شده",
                Key = PaymentStatusKeys.Refunded,
                Description = "وجه پرداخت بازگردانده شده است",
                ColorClass = "info",
                IconClass = "fa-undo",
                DisplayOrder = 5,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        #endregion

        #region تنظیمات CloudProvider

        // تنظیمات WebCloudProviderType
        modelBuilder.Entity<WebCloudProviderType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameEn).HasMaxLength(100);
            entity.Property(e => e.IconClass).HasMaxLength(50);
            entity.Property(e => e.ColorClass).HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebCloudProvider
        modelBuilder.Entity<WebCloudProvider>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Host).HasMaxLength(200);
            entity.Property(e => e.ApiBaseUrl).HasMaxLength(500);

            entity.HasOne(e => e.Type)
                .WithMany(t => t.CloudProviders)
                .HasForeignKey(e => e.TypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.TypeId);
            entity.HasIndex(e => e.IsActive);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebCloudProviderNode
        modelBuilder.Entity<WebCloudProviderNode>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DisplayName).HasMaxLength(200);
            entity.Property(e => e.ExternalNodeId).HasMaxLength(100);

            entity.HasOne(e => e.CloudProvider)
                .WithMany(p => p.Nodes)
                .HasForeignKey(e => e.CloudProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.CloudProviderId);
            entity.HasIndex(e => e.IsActive);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebCloudProviderCredential
        modelBuilder.Entity<WebCloudProviderCredential>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EncryptedUsername).HasMaxLength(500);
            entity.Property(e => e.EncryptedPassword).HasMaxLength(500);
            entity.Property(e => e.EncryptedApiToken).HasMaxLength(1000);
            entity.Property(e => e.EncryptedApiKey).HasMaxLength(500);
            entity.Property(e => e.EncryptedSecretKey).HasMaxLength(500);

            entity.HasOne(e => e.CloudProvider)
                .WithOne(p => p.Credential)
                .HasForeignKey<WebCloudProviderCredential>(e => e.CloudProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.CloudProviderId).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebProductItemCloudProvider
        modelBuilder.Entity<WebProductItemCloudProvider>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PackageName).HasMaxLength(200);
            entity.Property(e => e.PlanId).HasMaxLength(100);
            entity.Property(e => e.TemplateId).HasMaxLength(100);
            entity.Property(e => e.TemplateName).HasMaxLength(200);

            entity.HasOne(e => e.ProductItem)
                .WithMany()
                .HasForeignKey(e => e.ProductItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CloudProvider)
                .WithMany(cp => cp.ProductMappings)
                .HasForeignKey(e => e.CloudProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DefaultNode)
                .WithMany()
                .HasForeignKey(e => e.DefaultNodeId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => new { e.ProductItemId, e.CloudProviderId }).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        #endregion

        #region تنظیمات سرویس

        // تنظیمات WebServiceStatus
        modelBuilder.Entity<WebServiceStatus>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameEn).HasMaxLength(100);
            entity.Property(e => e.ColorClass).HasMaxLength(50);
            entity.Property(e => e.IconClass).HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebService
        modelBuilder.Entity<WebService>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ServiceNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Domain).HasMaxLength(200);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.ExternalServiceId).HasMaxLength(100);
            entity.Property(e => e.ExternalUsername).HasMaxLength(100);
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Currency).HasMaxLength(20);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ProductItem)
                .WithMany()
                .HasForeignKey(e => e.ProductItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.OrderItem)
                .WithMany()
                .HasForeignKey(e => e.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Status)
                .WithMany(s => s.Services)
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ServicePanel)
                .WithMany(cp => cp.Services)
                .HasForeignKey(e => e.ServicePanelId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.ServicePanelNode)
                .WithMany(n => n.Services)
                .HasForeignKey(e => e.ServicePanelNodeId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.ServiceNumber).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.ProductItemId);
            entity.HasIndex(e => e.StatusId);
            entity.HasIndex(e => e.ServicePanelId);
            entity.HasIndex(e => e.ExpiryDate);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebServiceCredential
        modelBuilder.Entity<WebServiceCredential>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CustomKey).HasMaxLength(100);
            entity.Property(e => e.Label).HasMaxLength(200);
            entity.Property(e => e.EncryptedValue).IsRequired();

            entity.HasOne(e => e.Service)
                .WithMany(s => s.Credentials)
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.ServiceId);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebServiceLog
        modelBuilder.Entity<WebServiceLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Message).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.MessageEn).HasMaxLength(1000);
            entity.Property(e => e.IpAddress).HasMaxLength(50);

            entity.HasOne(e => e.Service)
                .WithMany(s => s.Logs)
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.ServiceId);
            entity.HasIndex(e => e.Action);
            entity.HasIndex(e => e.CreatedDate);

            // لاگ‌ها حذف نمی‌شوند
        });

        // تنظیمات WebProvisioningJob
        modelBuilder.Entity<WebProvisioningJob>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.HangfireJobId).HasMaxLength(100);
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);

            entity.HasOne(e => e.Service)
                .WithMany(s => s.ProvisioningJobs)
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.ServiceId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.JobType);
            entity.HasIndex(e => e.ScheduledAt);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        #endregion

        #region تنظیمات تیکتینگ

        // تنظیمات WebTicketStatus
        modelBuilder.Entity<WebTicketStatus>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DisplayNameEn).HasMaxLength(100);
            entity.Property(e => e.IconClass).HasMaxLength(50);
            entity.Property(e => e.ColorClass).HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();
            entity.HasIndex(e => e.DisplayOrder);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebTicketPriority
        modelBuilder.Entity<WebTicketPriority>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DisplayNameEn).HasMaxLength(100);
            entity.Property(e => e.IconClass).HasMaxLength(50);
            entity.Property(e => e.ColorClass).HasMaxLength(50);

            entity.HasIndex(e => e.Key).IsUnique();
            entity.HasIndex(e => e.DisplayOrder);
            entity.HasIndex(e => e.SortValue);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebTicketCategory
        modelBuilder.Entity<WebTicketCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameEn).HasMaxLength(100);
            entity.Property(e => e.IconClass).HasMaxLength(50);
            entity.Property(e => e.ColorClass).HasMaxLength(50);

            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.ParentId);
            entity.HasIndex(e => e.DisplayOrder);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebTicketSettings
        modelBuilder.Entity<WebTicketSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Value).IsRequired().HasMaxLength(500);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ValueType).HasMaxLength(50);
            entity.Property(e => e.Group).HasMaxLength(100);

            entity.HasIndex(e => e.Key).IsUnique();

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebTicket
        modelBuilder.Entity<WebTicket>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TicketNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CustomerIp).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Status)
                .WithMany(s => s.Tickets)
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Priority)
                .WithMany(p => p.Tickets)
                .HasForeignKey(e => e.PriorityId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Tickets)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Order)
                .WithMany()
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Service)
                .WithMany()
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ProductItem)
                .WithMany()
                .HasForeignKey(e => e.ProductItemId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.AssignedToUser)
                .WithMany()
                .HasForeignKey(e => e.AssignedToUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.ClosedByUser)
                .WithMany()
                .HasForeignKey(e => e.ClosedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.TicketNumber).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.StatusId);
            entity.HasIndex(e => e.PriorityId);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.CurrentDepartment);
            entity.HasIndex(e => e.AssignedToUserId);
            entity.HasIndex(e => e.CreatedDate);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebTicketMessage
        modelBuilder.Entity<WebTicketMessage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.SenderIp).HasMaxLength(50);

            entity.HasOne(e => e.Ticket)
                .WithMany(t => t.Messages)
                .HasForeignKey(e => e.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Sender)
                .WithMany()
                .HasForeignKey(e => e.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.TicketId);
            entity.HasIndex(e => e.SenderId);
            entity.HasIndex(e => e.MessageType);
            entity.HasIndex(e => e.IsInternalNote);
            entity.HasIndex(e => e.CreatedDate);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebTicketAttachment
        modelBuilder.Entity<WebTicketAttachment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.StoredFileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.FileExtension).IsRequired().HasMaxLength(20);
            entity.Property(e => e.ContentType).HasMaxLength(100);

            entity.HasOne(e => e.Message)
                .WithMany(m => m.Attachments)
                .HasForeignKey(e => e.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.UploadedByUser)
                .WithMany()
                .HasForeignKey(e => e.UploadedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.MessageId);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebTicketAssignmentHistory
        modelBuilder.Entity<WebTicketAssignmentHistory>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Ticket)
                .WithMany(t => t.AssignmentHistory)
                .HasForeignKey(e => e.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.FromUser)
                .WithMany()
                .HasForeignKey(e => e.FromUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.ToUser)
                .WithMany()
                .HasForeignKey(e => e.ToUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.AssignedByUser)
                .WithMany()
                .HasForeignKey(e => e.AssignedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.TicketId);
            entity.HasIndex(e => e.CreatedDate);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        #endregion

        #region Seed Data تیکتینگ

        // Seed Data - وضعیت‌های تیکت
        modelBuilder.Entity<WebTicketStatus>().HasData(
            new WebTicketStatus
            {
                Id = 1,
                Key = TicketStatusKeys.Open,
                DisplayName = "باز",
                DisplayNameEn = "Open",
                Description = "تیکت جدید ایجاد شده",
                IconClass = "fa-folder-open",
                ColorClass = "primary",
                DisplayOrder = 1,
                IsFinal = false,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketStatus
            {
                Id = 2,
                Key = TicketStatusKeys.InProgress,
                DisplayName = "در حال بررسی",
                DisplayNameEn = "In Progress",
                Description = "تیکت در دست بررسی پشتیبانی است",
                IconClass = "fa-spinner",
                ColorClass = "info",
                DisplayOrder = 2,
                IsFinal = false,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketStatus
            {
                Id = 3,
                Key = TicketStatusKeys.WaitingForCustomer,
                DisplayName = "منتظر پاسخ مشتری",
                DisplayNameEn = "Waiting for Customer",
                Description = "منتظر پاسخ یا اقدام از طرف مشتری",
                IconClass = "fa-user-clock",
                ColorClass = "warning",
                DisplayOrder = 3,
                IsFinal = false,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketStatus
            {
                Id = 4,
                Key = TicketStatusKeys.WaitingForInternal,
                DisplayName = "منتظر بررسی داخلی",
                DisplayNameEn = "Waiting for Internal",
                Description = "نیاز به هماهنگی یا بررسی داخلی",
                IconClass = "fa-users-cog",
                ColorClass = "secondary",
                DisplayOrder = 4,
                IsFinal = false,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketStatus
            {
                Id = 5,
                Key = TicketStatusKeys.Resolved,
                DisplayName = "حل شده",
                DisplayNameEn = "Resolved",
                Description = "مشکل برطرف شده اما هنوز بسته نشده",
                IconClass = "fa-check",
                ColorClass = "success",
                DisplayOrder = 5,
                IsFinal = false,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketStatus
            {
                Id = 6,
                Key = TicketStatusKeys.Closed,
                DisplayName = "بسته شده",
                DisplayNameEn = "Closed",
                Description = "تیکت بسته شده است",
                IconClass = "fa-check-circle",
                ColorClass = "dark",
                DisplayOrder = 6,
                IsFinal = true,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketStatus
            {
                Id = 7,
                Key = TicketStatusKeys.Reopened,
                DisplayName = "بازگشایی شده",
                DisplayNameEn = "Reopened",
                Description = "تیکت بسته مجدداً باز شده",
                IconClass = "fa-redo",
                ColorClass = "warning",
                DisplayOrder = 7,
                IsFinal = false,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        // Seed Data - اولویت‌های تیکت
        modelBuilder.Entity<WebTicketPriority>().HasData(
            new WebTicketPriority
            {
                Id = 1,
                Key = TicketPriorityKeys.Low,
                DisplayName = "پایین",
                DisplayNameEn = "Low",
                Description = "اولویت پایین - زمان پاسخ‌گویی بالا",
                IconClass = "fa-arrow-down",
                ColorClass = "secondary",
                DisplayOrder = 4,
                SortValue = 1,
                FirstResponseDueHours = 48,
                ResolutionDueHours = 168,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketPriority
            {
                Id = 2,
                Key = TicketPriorityKeys.Normal,
                DisplayName = "عادی",
                DisplayNameEn = "Normal",
                Description = "اولویت معمولی",
                IconClass = "fa-minus",
                ColorClass = "info",
                DisplayOrder = 3,
                SortValue = 2,
                FirstResponseDueHours = 24,
                ResolutionDueHours = 72,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketPriority
            {
                Id = 3,
                Key = TicketPriorityKeys.High,
                DisplayName = "بالا",
                DisplayNameEn = "High",
                Description = "اولویت بالا - نیاز به رسیدگی سریع",
                IconClass = "fa-arrow-up",
                ColorClass = "warning",
                DisplayOrder = 2,
                SortValue = 3,
                FirstResponseDueHours = 8,
                ResolutionDueHours = 24,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketPriority
            {
                Id = 4,
                Key = TicketPriorityKeys.Critical,
                DisplayName = "بحرانی",
                DisplayNameEn = "Critical",
                Description = "اولویت بحرانی - فوری",
                IconClass = "fa-exclamation-triangle",
                ColorClass = "danger",
                DisplayOrder = 1,
                SortValue = 4,
                FirstResponseDueHours = 2,
                ResolutionDueHours = 8,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        // Seed Data - دسته‌بندی‌های تیکت
        modelBuilder.Entity<WebTicketCategory>().HasData(
            new WebTicketCategory
            {
                Id = 1,
                Name = "پشتیبانی فنی",
                NameEn = "Technical Support",
                Description = "مشکلات فنی و عملکردی سرویس‌ها",
                IconClass = "fa-cogs",
                ColorClass = "primary",
                DisplayOrder = 1,
                DefaultDepartment = (int)OrderApprovalSteps.TechnicalManager,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketCategory
            {
                Id = 2,
                Name = "مالی و حسابداری",
                NameEn = "Billing & Finance",
                Description = "سوالات مربوط به پرداخت، فاکتور و حساب کاربری",
                IconClass = "fa-credit-card",
                ColorClass = "success",
                DisplayOrder = 2,
                DefaultDepartment = (int)OrderApprovalSteps.Accounting,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketCategory
            {
                Id = 3,
                Name = "فروش",
                NameEn = "Sales",
                Description = "سوالات قبل از خرید و مشاوره",
                IconClass = "fa-shopping-cart",
                ColorClass = "info",
                DisplayOrder = 3,
                DefaultDepartment = null,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketCategory
            {
                Id = 4,
                Name = "پشتیبانی عمومی",
                NameEn = "General Support",
                Description = "سایر سوالات و درخواست‌ها",
                IconClass = "fa-question-circle",
                ColorClass = "secondary",
                DisplayOrder = 4,
                DefaultDepartment = null,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        // Seed Data - تنظیمات تیکت
        modelBuilder.Entity<WebTicketSettings>().HasData(
            new WebTicketSettings
            {
                Id = 1,
                Key = TicketSettingsKeys.MaxFileSizeMB,
                Value = "10",
                DisplayName = "حداکثر حجم فایل (مگابایت)",
                Description = "حداکثر حجم هر فایل ضمیمه به مگابایت",
                ValueType = "Number",
                Group = "فایل",
                DisplayOrder = 1,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketSettings
            {
                Id = 2,
                Key = TicketSettingsKeys.AllowedFileExtensions,
                Value = "jpg,jpeg,png,gif,pdf,doc,docx,xls,xlsx,zip,rar,txt",
                DisplayName = "پسوندهای مجاز فایل",
                Description = "لیست پسوندهای مجاز برای فایل‌های ضمیمه (با کاما جدا شوند)",
                ValueType = "Text",
                Group = "فایل",
                DisplayOrder = 2,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketSettings
            {
                Id = 3,
                Key = TicketSettingsKeys.MaxFilesPerMessage,
                Value = "5",
                DisplayName = "حداکثر تعداد فایل در هر پیام",
                Description = "حداکثر تعداد فایل قابل ارسال در هر پیام",
                ValueType = "Number",
                Group = "فایل",
                DisplayOrder = 3,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketSettings
            {
                Id = 4,
                Key = TicketSettingsKeys.MaxOpenTicketsPerUser,
                Value = "10",
                DisplayName = "حداکثر تیکت باز برای هر کاربر",
                Description = "حداکثر تعداد تیکت باز همزمان برای هر کاربر",
                ValueType = "Number",
                Group = "عمومی",
                DisplayOrder = 4,
                CreatedDate = new DateTime(2025, 1, 1)
            },
            new WebTicketSettings
            {
                Id = 5,
                Key = TicketSettingsKeys.UploadPath,
                Value = "uploads/tickets",
                DisplayName = "مسیر ذخیره فایل‌ها",
                Description = "مسیر نسبی برای ذخیره فایل‌های تیکت",
                ValueType = "Text",
                Group = "فایل",
                DisplayOrder = 5,
                CreatedDate = new DateTime(2025, 1, 1)
            }
        );

        #endregion

        #region تنظیمات پشتیبان‌گیری

        // تنظیمات WebBackupFolder
        modelBuilder.Entity<WebBackupFolder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.FolderPath).IsRequired().HasMaxLength(500);

            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.DisplayOrder);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebBackupSettings
        modelBuilder.Entity<WebBackupSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BackupStoragePath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.DefaultZipPassword).HasMaxLength(200);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebBackupSchedule
        modelBuilder.Entity<WebBackupSchedule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.TransferHost).HasMaxLength(200);
            entity.Property(e => e.TransferUsername).HasMaxLength(100);
            entity.Property(e => e.TransferPassword).HasMaxLength(500);
            entity.Property(e => e.TransferRemotePath).HasMaxLength(500);

            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.NextRunTime);
            entity.HasIndex(e => e.DisplayOrder);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // تنظیمات WebBackupHistory
        modelBuilder.Entity<WebBackupHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).HasMaxLength(300);
            entity.Property(e => e.FilePath).HasMaxLength(1000);
            entity.Property(e => e.UserDescription).HasMaxLength(500);
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);
            entity.Property(e => e.CurrentStatusMessage).HasMaxLength(500);
            entity.Property(e => e.TransferErrorMessage).HasMaxLength(2000);

            entity.HasOne(e => e.Schedule)
                .WithMany()
                .HasForeignKey(e => e.ScheduleId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.ScheduleId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.BackupType);
            entity.HasIndex(e => e.StartTime);
            entity.HasIndex(e => e.CreatedDate);

            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        #endregion
    }
}
