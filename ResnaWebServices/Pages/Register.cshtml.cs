using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;
using ResnaWebServices.DataLayer.DTOs;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;

namespace ResnaWebServices.Pages;

public class RegisterModel : PageModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;

    public RegisterModel(IUnitOfWork unitOfWork, AuditLogService auditLogService)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
    }

    [BindProperty]
    public RegisterCustomerDto Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // بررسی تکراری نبودن ایمیل
        if (!await _unitOfWork.Users.IsEmailUniqueAsync(Input.Email))
        {
            ModelState.AddModelError("Input.Email", "این ایمیل قبلاً ثبت شده است");
            return Page();
        }

        // بررسی تکراری نبودن شماره موبایل
        if (!await _unitOfWork.Users.IsPhoneNumberUniqueAsync(Input.PhoneNumber))
        {
            ModelState.AddModelError("Input.PhoneNumber", "این شماره موبایل قبلاً ثبت شده است");
            return Page();
        }

        try
        {
            // ایجاد کاربر جدید (مشتری)
            var newUser = new User
            {
                Username = Input.Email,
                Email = Input.Email,
                PasswordHash = Input.Password.ToSHA256(),
                FirstName = Input.FirstName,
                LastName = Input.LastName,
                PhoneNumber = Input.PhoneNumber,
                Status = UserStatus.Active,
                CustomerType = CustomerType.Customer,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Users.AddAsync(newUser);
            await _unitOfWork.SaveChangesAsync();

            // ثبت لاگ
            await _auditLogService.LogCreateAsync("User", newUser.Id, new
            {
                newUser.Email,
                newUser.FirstName,
                newUser.LastName,
                newUser.PhoneNumber
            }, $"ثبت‌نام مشتری جدید: {newUser.Email}");

            // ایجاد Claims
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, newUser.Id.ToString()),
                new(ClaimTypes.Name, newUser.Username),
                new(ClaimTypes.Email, newUser.Email),
                new("CustomerType", ((byte)newUser.CustomerType).ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // لاگین خودکار
            await HttpContext.SignInAsync("CookieAuth", claimsPrincipal, new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
            });

            // به‌روزرسانی آخرین ورود
            newUser.LastLoginDate = DateTime.Now;
            _unitOfWork.Users.Update(newUser);
            await _unitOfWork.SaveChangesAsync();

            // ثبت لاگ ورود
            await _auditLogService.LogLoginAsync(newUser.Email, true);

            // هدایت به پنل مشتری
            return Redirect("/CustomerArea/Dashboard");
        }
        catch (Exception)
        {
            ErrorMessage = "خطایی در فرآیند ثبت‌نام رخ داد. لطفاً دوباره تلاش کنید.";
            return Page();
        }
    }
}
