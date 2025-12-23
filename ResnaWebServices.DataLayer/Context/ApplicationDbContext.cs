using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Entities;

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
    }
}
