using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResnaWebServices.CommonLayer;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.CommonLayer.PublicClasses;
using ResnaWebServices.DataLayer.Services;

public class LoginModel : PageModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;

    public LoginModel(IUnitOfWork unitOfWork, AuditLogService auditLogService)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "نام کاربری الزامی است")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // پیدا کردن کاربر
        var user = await _unitOfWork.Users.GetByUsernameAsync(Input.Username);

        if (user == null)
        {
            // ثبت لاگ تلاش ناموفق
            await _auditLogService.LogLoginAsync(Input.Username, false);
            
            ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور اشتباه است");
            return Page();
        }

        // بررسی رمز عبور
        var hashedPassword = Input.Password.ToSHA256();
        if (user.PasswordHash != hashedPassword)
        {
            // ثبت لاگ تلاش ناموفق
            await _auditLogService.LogLoginAsync(Input.Username, false);
            
            ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور اشتباه است");
            return Page();
        }

        // بررسی وضعیت کاربر
        if (user.Status != ResnaWebServices.CommonLayer.Enums.UserStatus.Active)
        {
            ModelState.AddModelError(string.Empty, "حساب کاربری شما غیرفعال است");
            return Page();
        }

        // دریافت نقش‌های کاربر
        var userWithRoles = await _unitOfWork.Users.GetWithRolesAsync(user.Id);
        var roles = userWithRoles?.UserRoles.Select(ur => ur.Role.Name).ToList() ?? [];

        // ایجاد Claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new("CustomerType", ((byte)user.CustomerType).ToString())
        };

        // اضافه کردن نقش‌ها به Claims
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        // لاگین کردن
        await HttpContext.SignInAsync("CookieAuth", claimsPrincipal, new AuthenticationProperties
        {
            IsPersistent = Input.RememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
        });

        // به‌روزرسانی آخرین ورود
        user.LastLoginDate = DateTime.Now;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ ورود موفق
        await _auditLogService.LogLoginAsync(user.Username, true);

        // تعیین مسیر بر اساس نوع کاربر
        if (returnUrl == null || returnUrl == "/")
        {
            returnUrl = user.CustomerType == ResnaWebServices.CommonLayer.Enums.CustomerType.Customer
                ? "/CustomerArea/Dashboard"
                : "/AdminArea/Dashboard";
        }

        return LocalRedirect(returnUrl);
    }
}
