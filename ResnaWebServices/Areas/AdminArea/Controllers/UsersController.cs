using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.DTOs;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class UsersController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly AuditLogService _auditLogService;

    public UsersController(
        IUnitOfWork unitOfWork, 
        ApplicationDbContext context, 
        IHubContext<NotificationHub> hubContext,
        AuditLogService auditLogService)
    {
        _unitOfWork = unitOfWork;
        _context = context;
        _hubContext = hubContext;
        _auditLogService = auditLogService;
    }

    // GET: AdminArea/Users
    public async Task<IActionResult> Index()
    {
        var systemUsers = await _unitOfWork.Users.GetSystemUsersWithRolesAsync();

        var viewModel = systemUsers.Select(u => new UserViewModel
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName,
            PhoneNumber = u.PhoneNumber,
            Status = u.Status,
            CustomerType = u.CustomerType,
            CreatedDate = u.CreatedDate,
            Roles = u.UserRoles.Select(ur => ur.Role.DisplayName).ToList()
        }).ToList();

        return View(viewModel);
    }

    // GET: AdminArea/Users/Customers - لیست مشتریان
    public async Task<IActionResult> Customers()
    {
        var customers = await _unitOfWork.Users.GetCustomersWithRolesAsync();

        var viewModel = customers.Select(u => new UserViewModel
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName,
            PhoneNumber = u.PhoneNumber,
            Status = u.Status,
            CustomerType = u.CustomerType,
            CreatedDate = u.CreatedDate,
            Roles = u.UserRoles.Select(ur => ur.Role.DisplayName).ToList()
        }).ToList();

        return View(viewModel);
    }

    // GET: AdminArea/Users/CustomerDetails/5 - جزئیات مشتری
    public async Task<IActionResult> CustomerDetails(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null || user.CustomerType != CustomerType.Customer)
        {
            return NotFound();
        }

        var profile = await _unitOfWork.CustomerProfiles.GetByUserIdAsync(id);

        var viewModel = new CustomerProfileViewModel
        {
            Id = profile?.Id ?? 0,
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Status = user.Status,
            NationalCode = profile?.NationalCode,
            Address = profile?.Address,
            City = profile?.City,
            Province = profile?.Province,
            PostalCode = profile?.PostalCode,
            BirthDate = profile?.BirthDate,
            CompanyName = profile?.CompanyName,
            CompanyRegistrationNumber = profile?.CompanyRegistrationNumber,
            EconomicCode = profile?.EconomicCode,
            Notes = profile?.Notes,
            CreatedDate = profile?.CreatedDate ?? user.CreatedDate,
            ModifiedDate = profile?.ModifiedDate
        };

        return View(viewModel);
    }

    // GET: AdminArea/Users/EditCustomer/5 - ویرایش مشتری
    public async Task<IActionResult> EditCustomer(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null || user.CustomerType != CustomerType.Customer)
        {
            return NotFound();
        }

        var profile = await _unitOfWork.CustomerProfiles.GetByUserIdAsync(id);

        var dto = new CustomerProfileDto
        {
            Id = profile?.Id ?? 0,
            UserId = user.Id,
            NationalCode = profile?.NationalCode,
            Address = profile?.Address,
            City = profile?.City,
            Province = profile?.Province,
            PostalCode = profile?.PostalCode,
            BirthDate = profile?.BirthDate,
            CompanyName = profile?.CompanyName,
            CompanyRegistrationNumber = profile?.CompanyRegistrationNumber,
            EconomicCode = profile?.EconomicCode,
            Notes = profile?.Notes
        };

        ViewBag.Username = user.Username;
        ViewBag.Email = user.Email;
        ViewBag.FullName = user.FullName;

        return View(dto);
    }

    // POST: AdminArea/Users/EditCustomer/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCustomer(int id, CustomerProfileDto input)
    {
        if (id != input.UserId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(input.UserId);
            ViewBag.Username = user?.Username;
            ViewBag.Email = user?.Email;
            ViewBag.FullName = user?.FullName;
            return View(input);
        }

        var existingProfile = await _unitOfWork.CustomerProfiles.GetByUserIdAsync(input.UserId);

        if (existingProfile == null)
        {
            // ایجاد پروفایل جدید
            var newProfile = new UserCustomerProfile
            {
                UserId = input.UserId,
                NationalCode = input.NationalCode,
                Address = input.Address,
                City = input.City,
                Province = input.Province,
                PostalCode = input.PostalCode,
                BirthDate = input.BirthDate,
                CompanyName = input.CompanyName,
                CompanyRegistrationNumber = input.CompanyRegistrationNumber,
                EconomicCode = input.EconomicCode,
                Notes = input.Notes,
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.CustomerProfiles.AddAsync(newProfile);
            await _unitOfWork.SaveChangesAsync();

            await _auditLogService.LogCreateAsync("UserCustomerProfile", newProfile.Id, input, $"ایجاد پروفایل مشتری توسط ادمین - UserId: {input.UserId}");
        }
        else
        {
            var oldValues = new
            {
                existingProfile.NationalCode,
                existingProfile.Address,
                existingProfile.City,
                existingProfile.Province,
                existingProfile.PostalCode,
                existingProfile.BirthDate
            };

            existingProfile.NationalCode = input.NationalCode;
            existingProfile.Address = input.Address;
            existingProfile.City = input.City;
            existingProfile.Province = input.Province;
            existingProfile.PostalCode = input.PostalCode;
            existingProfile.BirthDate = input.BirthDate;
            existingProfile.CompanyName = input.CompanyName;
            existingProfile.CompanyRegistrationNumber = input.CompanyRegistrationNumber;
            existingProfile.EconomicCode = input.EconomicCode;
            existingProfile.Notes = input.Notes;
            existingProfile.ModifiedDate = DateTime.Now;

            _unitOfWork.CustomerProfiles.Update(existingProfile);
            await _unitOfWork.SaveChangesAsync();

            await _auditLogService.LogUpdateAsync("UserCustomerProfile", existingProfile.Id, oldValues, input, $"ویرایش پروفایل مشتری توسط ادمین - UserId: {input.UserId}");
        }

        TempData["SuccessMessage"] = "اطلاعات مشتری با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(CustomerDetails), new { id = input.UserId });
    }

    // GET: AdminArea/Users/CreateCustomer - ایجاد مشتری جدید
    public IActionResult CreateCustomer()
    {
        return View();
    }

    // POST: AdminArea/Users/CreateCustomer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCustomer(CreateUserDto input)
    {
        // تنظیم نوع کاربر به مشتری
        input.CustomerType = CustomerType.Customer;

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        // بررسی تکراری نبودن نام کاربری
        if (!await _unitOfWork.Users.IsUsernameUniqueAsync(input.Username))
        {
            ModelState.AddModelError("Username", "این نام کاربری قبلاً ثبت شده است");
            return View(input);
        }

        // بررسی تکراری نبودن ایمیل
        if (!await _unitOfWork.Users.IsEmailUniqueAsync(input.Email))
        {
            ModelState.AddModelError("Email", "این ایمیل قبلاً ثبت شده است");
            return View(input);
        }

        // ایجاد کاربر جدید
        var newUser = new User
        {
            Username = input.Username,
            Email = input.Email,
            PasswordHash = input.Password.ToSHA256(),
            FirstName = input.FirstName,
            LastName = input.LastName,
            PhoneNumber = input.PhoneNumber,
            Status = UserStatus.Active,
            CustomerType = CustomerType.Customer,
            CreatedDate = DateTime.Now
        };

        await _unitOfWork.Users.AddAsync(newUser);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("User", newUser.Id, input, $"ایجاد مشتری جدید: {newUser.Username}");

        // ارسال نوتیفیکیشن
        await _hubContext.Clients.All.SendAsync("UserCreated", newUser.Username);

        TempData["SuccessMessage"] = "مشتری جدید با موفقیت ایجاد شد";
        return RedirectToAction(nameof(CustomerDetails), new { id = newUser.Id });
    }

    // GET: AdminArea/Users/Create
    public async Task<IActionResult> Create()
    {
        await LoadRolesAsync();
        return View();
    }

    // POST: AdminArea/Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserDto input)
    {
        if (!ModelState.IsValid)
        {
            await LoadRolesAsync();
            return View(input);
        }

        // بررسی تکراری نبودن نام کاربری
        if (!await _unitOfWork.Users.IsUsernameUniqueAsync(input.Username))
        {
            ModelState.AddModelError("Username", "این نام کاربری قبلاً ثبت شده است");
            await LoadRolesAsync();
            return View(input);
        }

        // بررسی تکراری نبودن ایمیل
        if (!await _unitOfWork.Users.IsEmailUniqueAsync(input.Email))
        {
            ModelState.AddModelError("Email", "این ایمیل قبلاً ثبت شده است");
            await LoadRolesAsync();
            return View(input);
        }

        // ساخت کاربر جدید
        var user = new User
        {
            Username = input.Username,
            Email = input.Email,
            PasswordHash = input.Password.ToSHA256(),
            FirstName = input.FirstName,
            LastName = input.LastName,
            PhoneNumber = input.PhoneNumber,
            Status = UserStatus.Active,
            CreatedDate = DateTime.Now
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        // تخصیص نقش‌ها
        if (input.RoleIds != null && input.RoleIds.Count > 0)
        {
            foreach (var roleId in input.RoleIds)
            {
                var userRole = new UserRole
                {
                    UserId = user.Id,
                    RoleId = roleId,
                    CreatedDate = DateTime.Now
                };
                await _context.UserRoles.AddAsync(userRole);
            }
            await _context.SaveChangesAsync();
        }

        // ارسال نوتیفیکیشن Real-time
        await _hubContext.Clients.All.SendAsync("UserCreated", user.Username);

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("User", user.Id, new { user.Username, user.Email, user.FirstName, user.LastName }, $"ایجاد کاربر جدید: {user.Username}");

        TempData["SuccessMessage"] = $"کاربر {user.Username} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/Users/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var input = new UpdateUserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Status = user.Status
        };

        return View(input);
    }

    // POST: AdminArea/Users/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateUserDto input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var user = await _unitOfWork.Users.GetByIdAsync(input.Id);
        if (user == null)
        {
            return NotFound();
        }

        // ذخیره مقادیر قبلی برای لاگ
        var oldValues = new
        {
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.Status
        };

        // بررسی تکراری نبودن نام کاربری
        if (!await _unitOfWork.Users.IsUsernameUniqueAsync(input.Username, input.Id))
        {
            ModelState.AddModelError("Username", "این نام کاربری قبلاً ثبت شده است");
            return View(input);
        }

        // بررسی تکراری نبودن ایمیل
        if (!await _unitOfWork.Users.IsEmailUniqueAsync(input.Email, input.Id))
        {
            ModelState.AddModelError("Email", "این ایمیل قبلاً ثبت شده است");
            return View(input);
        }

        // به‌روزرسانی اطلاعات
        user.Username = input.Username;
        user.Email = input.Email;
        user.FirstName = input.FirstName;
        user.LastName = input.LastName;
        user.PhoneNumber = input.PhoneNumber;
        user.Status = input.Status;

        // تغییر رمز عبور (در صورت وارد کردن)
        if (!string.IsNullOrWhiteSpace(input.NewPassword))
        {
            user.PasswordHash = input.NewPassword.ToSHA256();
        }

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ ویرایش
        var newValues = new
        {
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.Status
        };
        await _auditLogService.LogUpdateAsync("User", user.Id, oldValues, newValues, $"ویرایش کاربر: {user.Username}");

        TempData["SuccessMessage"] = "اطلاعات کاربر با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/Users/DeleteModal/5 - نمایش مودال حذف مشتری
    [HttpGet]
    public async Task<IActionResult> DeleteModal(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var viewModel = new UserViewModel
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Status = user.Status,
            CustomerType = user.CustomerType,
            CreatedDate = user.CreatedDate
        };

        return PartialView("_DeleteModal", viewModel);
    }

    // POST: AdminArea/Users/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        // ذخیره اطلاعات قبل از حذف برای لاگ
        var oldValues = new
        {
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName
        };

        // تعیین مسیر بازگشت بر اساس نوع کاربر
        var isCustomer = user.CustomerType == CustomerType.Customer;

        // حذف نرم (Soft Delete)
        _unitOfWork.Users.SoftDelete(user);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ حذف
        await _auditLogService.LogDeleteAsync("User", user.Id, oldValues, $"حذف کاربر: {user.Username}");

        TempData["SuccessMessage"] = $"کاربر {user.Username} با موفقیت حذف شد";
        return RedirectToAction(isCustomer ? nameof(Customers) : nameof(Index));
    }

    // GET: AdminArea/Users/AssignRole/5
    public async Task<IActionResult> AssignRole(int id)
    {
        var user = await _unitOfWork.Users.GetWithRolesAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        ViewBag.UserName = user.Username;
        ViewBag.UserId = user.Id;

        // دریافت تمام نقش‌ها
        var roles = await _unitOfWork.Roles.GetAllAsync();
        ViewBag.AvailableRoles = roles.Select(r => new RoleViewModel
        {
            Id = r.Id,
            Name = r.Name,
            DisplayName = r.DisplayName,
            Description = r.Description
        }).ToList();

        // نقش‌های فعلی کاربر
        ViewBag.UserRoleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();

        var model = new AssignRoleDto 
        { 
            UserId = user.Id, 
            RoleIds = user.UserRoles.Select(ur => ur.RoleId).ToList() 
        };
        
        return View(model);
    }

    // POST: AdminArea/Users/AssignRole
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(AssignRoleDto input)
    {
        var user = await _unitOfWork.Users.GetWithRolesAsync(input.UserId);
        if (user == null)
        {
            return NotFound();
        }

        // حذف نقش‌های قبلی
        var existingRoles = _context.UserRoles.Where(ur => ur.UserId == user.Id);
        _context.UserRoles.RemoveRange(existingRoles);

        // افزودن نقش‌های جدید
        if (input.RoleIds != null && input.RoleIds.Count > 0)
        {
            foreach (var roleId in input.RoleIds)
            {
                var newUserRole = new UserRole
                {
                    UserId = user.Id,
                    RoleId = roleId,
                    CreatedDate = DateTime.Now
                };
                await _context.UserRoles.AddAsync(newUserRole);
            }
        }

        await _context.SaveChangesAsync();

        // ثبت لاگ تخصیص نقش
        await _auditLogService.LogAssignRoleAsync(user.Id, user.Username, input.RoleIds ?? []);

        // ارسال نوتیفیکیشن
        var roleNames = string.Join(", ", input.RoleIds);
        await _hubContext.Clients.All.SendAsync("RoleAssigned", user.Username, roleNames);

        TempData["SuccessMessage"] = "نقش‌ها با موفقیت تخصیص داده شدند";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/Users/UserLogs/5
    public async Task<IActionResult> UserLogs(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        ViewBag.Username = user.Username;
        ViewBag.UserId = user.Id;

        var logs = await _unitOfWork.AuditLogs.GetByUserIdAsync(id);
        
        var viewModel = logs.Select(l => new AuditLogViewModel
        {
            Id = l.Id,
            UserId = l.UserId,
            Username = l.Username,
            LogType = l.LogType,
            LogTypeText = GetLogTypeText(l.LogType),
            LogLevel = l.LogLevel,
            LogLevelText = GetLogLevelText(l.LogLevel),
            EntityName = l.EntityName,
            EntityId = l.EntityId,
            OldValues = l.OldValues,
            NewValues = l.NewValues,
            IpAddress = l.IpAddress,
            UserAgent = l.UserAgent,
            RequestUrl = l.RequestUrl,
            HttpMethod = l.HttpMethod,
            Description = l.Description,
            ErrorDetails = l.ErrorDetails,
            Duration = l.Duration,
            CreatedDate = l.CreatedDate,
            CreatedDatePersian = l.CreatedDate.ToPersianDate()
        }).ToList();

        return View(viewModel);
    }

    private string GetLogTypeText(LogType logType)
    {
        return logType switch
        {
            LogType.Login => "ورود",
            LogType.Logout => "خروج",
            LogType.Create => "ایجاد",
            LogType.Update => "ویرایش",
            LogType.Delete => "حذف",
            LogType.View => "مشاهده",
            LogType.Error => "خطا",
            LogType.SecurityFailed => "تلاش ناموفق",
            LogType.AssignRole => "تخصیص نقش",
            LogType.ChangePassword => "تغییر رمز",
            _ => "نامشخص"
        };
    }

    private string GetLogLevelText(CommonLayer.Enums.LogLevel logLevel)
    {
        return logLevel switch
        {
            CommonLayer.Enums.LogLevel.Information => "اطلاعات",
            CommonLayer.Enums.LogLevel.Warning => "هشدار",
            CommonLayer.Enums.LogLevel.Error => "خطا",
            CommonLayer.Enums.LogLevel.Critical => "بحرانی",
            _ => "نامشخص"
        };
    }

    private async Task LoadRolesAsync()
    {
        var roles = await _unitOfWork.Roles.GetAllAsync();
        ViewBag.AvailableRoles = roles.Select(r => new RoleViewModel
        {
            Id = r.Id,
            Name = r.Name,
            DisplayName = r.DisplayName,
            Description = r.Description
        }).ToList();
    }

    /// <summary>
    /// نمایش مودال تغییر رمز عبور کاربر
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ChangePasswordModal(int id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var model = new ChangePasswordByAdminDto
        {
            UserId = user.Id,
            Username = user.Username,
            FullName = user.FullName
        };

        return PartialView("_ChangePasswordModal", model);
    }

    /// <summary>
    /// تغییر رمز عبور کاربر توسط ادمین
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordByAdminDto input)
    {
        // بررسی وجود داده‌ها
        if (input == null)
        {
            TempData["ErrorMessage"] = "داده‌های ورودی نامعتبر است";
            return RedirectToAction(nameof(Customers));
        }

        // بررسی خالی نبودن رمز عبور
        if (string.IsNullOrWhiteSpace(input.NewPassword) || string.IsNullOrWhiteSpace(input.ConfirmPassword))
        {
            TempData["ErrorMessage"] = "لطفاً رمز عبور و تکرار آن را وارد کنید";
            return RedirectToAction(nameof(Customers));
        }

        // بررسی حداقل طول رمز عبور
        if (input.NewPassword.Length < 3)
        {
            TempData["ErrorMessage"] = "رمز عبور باید حداقل 3 کاراکتر باشد";
            return RedirectToAction(nameof(Customers));
        }

        // بررسی تطابق رمز عبور - مهم‌ترین بررسی
        if (input.NewPassword != input.ConfirmPassword)
        {
            TempData["ErrorMessage"] = "رمز عبور و تکرار آن یکسان نیستند";
            return RedirectToAction(nameof(Customers));
        }

        // بررسی ModelState
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "لطفاً اطلاعات را به درستی وارد کنید";
            return RedirectToAction(nameof(Customers));
        }

        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(input.UserId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "کاربر یافت نشد";
                return RedirectToAction(nameof(Customers));
            }

            // هش کردن رمز عبور جدید
            var hashedPassword = input.NewPassword.ToSHA256();

            // تغییر رمز عبور
            var result = await _unitOfWork.Users.ChangePasswordAsync(input.UserId, hashedPassword);
            
            if (!result)
            {
                TempData["ErrorMessage"] = "خطا در تغییر رمز عبور";
                return RedirectToAction(nameof(Customers));
            }

            await _unitOfWork.SaveChangesAsync();

            // ثبت لاگ تغییر رمز (بدون ذکر رمز عبور)
            await _auditLogService.LogAsync(
                LogType.ChangePassword,
                $"تغییر رمز عبور کاربر {user.Username} توسط ادمین",
                "User",
                user.Id);

            TempData["SuccessMessage"] = $"رمز عبور کاربر {user.Username} با موفقیت تغییر یافت";
            
            // بازگشت به صفحه مشتریان یا کاربران بسته به نوع کاربر
            if (user.CustomerType == CustomerType.Customer)
            {
                return RedirectToAction(nameof(Customers));
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            // ثبت لاگ خطا
            await _auditLogService.LogAsync(
                LogType.Error,
                $"خطا در تغییر رمز عبور کاربر #{input.UserId}: {ex.Message}",
                "User",
                input.UserId,
                logLevel: CommonLayer.Enums.LogLevel.Error,
                errorDetails: ex.StackTrace);

            TempData["ErrorMessage"] = "خطا در تغییر رمز عبور";
            return RedirectToAction(nameof(Customers));
        }
    }
}
