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

            entity.HasIndex(e => e.Slug).IsUnique();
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
    }
}
