using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.DataLayer.DTOs;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.CustomerArea.Controllers;

[Area("CustomerArea")]
[Authorize]
public class ProfileController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;

    public ProfileController(IUnitOfWork unitOfWork, AuditLogService auditLogService)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
    }

    // GET: CustomerArea/Profile
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        
        if (user == null)
        {
            return RedirectToPage("/Logout");
        }

        var profile = await _unitOfWork.CustomerProfiles.GetByUserIdAsync(userId);

        var viewModel = new CustomerProfileViewModel
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Status = user.Status,
            Id = profile?.Id ?? 0,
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
            CreatedDate = profile?.CreatedDate ?? DateTime.Now
        };

        return View(viewModel);
    }

    // GET: CustomerArea/Profile/Edit
    public async Task<IActionResult> Edit()
    {
        var userId = GetCurrentUserId();
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        
        if (user == null)
        {
            return RedirectToPage("/Logout");
        }

        var profile = await _unitOfWork.CustomerProfiles.GetByUserIdAsync(userId);

        var dto = new CustomerProfileDto
        {
            UserId = user.Id,
            Id = profile?.Id ?? 0,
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

    // POST: CustomerArea/Profile/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CustomerProfileDto input)
    {
        var userId = GetCurrentUserId();
        
        if (!ModelState.IsValid)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            ViewBag.Username = user?.Username;
            ViewBag.Email = user?.Email;
            ViewBag.FullName = user?.FullName;
            return View(input);
        }

        var existingProfile = await _unitOfWork.CustomerProfiles.GetByUserIdAsync(userId);

        if (existingProfile == null)
        {
            // ایجاد پروفایل جدید
            var newProfile = new UserCustomerProfile
            {
                UserId = userId,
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

            await _auditLogService.LogCreateAsync("UserCustomerProfile", newProfile.Id, input, "ایجاد پروفایل مشتری");
        }
        else
        {
            // ذخیره مقادیر قبلی
            var oldValues = new
            {
                existingProfile.NationalCode,
                existingProfile.Address,
                existingProfile.City,
                existingProfile.Province,
                existingProfile.PostalCode,
                existingProfile.BirthDate
            };

            // به‌روزرسانی پروفایل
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

            await _auditLogService.LogUpdateAsync("UserCustomerProfile", existingProfile.Id, oldValues, input, "به‌روزرسانی پروفایل مشتری");
        }

        TempData["SuccessMessage"] = "اطلاعات پروفایل با موفقیت ذخیره شد";
        return RedirectToAction(nameof(Index));
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
    }
}
