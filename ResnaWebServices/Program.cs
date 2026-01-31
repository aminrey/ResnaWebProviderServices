using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Repositories;
using ResnaWebServices.WebSite.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews(); // افزودن MVC Controllers
builder.Services.AddRazorPages();
builder.Services.AddSignalR(); // Real-time با SignalR

// AutoMapper
builder.Services.AddAutoMapper(
    typeof(ResnaWebServices.DataLayer.Mappings.MappingProfile),
    typeof(ResnaWebServices.DataLayer.Mappings.ServicePanelMappingProfile),
    typeof(ResnaWebServices.DataLayer.Mappings.ServiceMappingProfile),
    typeof(ResnaWebServices.DataLayer.Mappings.TicketMappingProfile),
    typeof(ResnaWebServices.DataLayer.Mappings.BackupMappingProfile)
);

// Entity Framework Core با SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("ResnaWebServices.DataLayer")
    )
);


// Dependency Injection: Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Dependency Injection: Audit Log Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.AuditLogService>();
builder.Services.AddHttpContextAccessor();

// Dependency Injection: Pricing Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.IPricingService, ResnaWebServices.DataLayer.Services.PricingService>();

// Dependency Injection: Price Report Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.IPriceReportService, ResnaWebServices.DataLayer.Services.PriceReportService>();

// Dependency Injection: Cart Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.ICartService, ResnaWebServices.DataLayer.Services.CartService>();

// Dependency Injection: Order Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.IOrderService, ResnaWebServices.DataLayer.Services.OrderService>();

// Dependency Injection: Order Approval Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.IOrderApprovalService, ResnaWebServices.DataLayer.Services.OrderApprovalService>();

// Dependency Injection: Payment Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.IPaymentService, ResnaWebServices.DataLayer.Services.PaymentService>();

// Dependency Injection: Payment Gateway Factory
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.PaymentGateways.PaymentGatewayFactory>();

// Dependency Injection: Ticket Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.ITicketService, ResnaWebServices.DataLayer.Services.TicketService>();

// Dependency Injection: Database Seeder Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.DatabaseSeederService>();

// Dependency Injection: Backup Service
builder.Services.AddScoped<ResnaWebServices.DataLayer.Services.BackupService>();

// Hosted Service: Backup Scheduler
builder.Services.AddHostedService<ResnaWebServices.DataLayer.Services.BackupSchedulerService>();

// Session برای لاگین
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Authentication & Authorization
builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.AccessDeniedPath = "/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("SuperAdmin", "Admin"));
});

var app = builder.Build();

// ✅ مقداردهی اولیه دیتابیس و ساخت کاربر Admin
await DbInitializer.InitializeAsync(app.Services);

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Map Controllers for AdminArea
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapRazorPages();
app.MapHub<NotificationHub>("/notificationHub"); // SignalR Hub
app.MapHub<ResnaWebServices.Hubs.BackupProgressHub>("/backupProgressHub"); // Backup Progress Hub

app.Run();
