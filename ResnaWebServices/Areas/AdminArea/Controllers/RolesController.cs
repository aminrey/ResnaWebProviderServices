using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.DataLayer.DTOs;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class RolesController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public RolesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: AdminArea/Roles
    public async Task<IActionResult> Index()
    {
        var roles = await _unitOfWork.Roles.GetAllAsync();

        var viewModel = roles.Select(r => new RoleViewModel
        {
            Id = r.Id,
            Name = r.Name,
            DisplayName = r.DisplayName,
            Description = r.Description,
            IsSystemRole = r.IsSystemRole,
            CreatedDate = r.CreatedDate,
            UsersCount = r.UserRoles.Count
        }).ToList();

        return View(viewModel);
    }

    // GET: AdminArea/Roles/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: AdminArea/Roles/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRoleDto input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        // بررسی تکراری نبودن نام نقش
        if (!await _unitOfWork.Roles.IsRoleNameUniqueAsync(input.Name))
        {
            ModelState.AddModelError("Name", "این نام نقش قبلاً ثبت شده است");
            return View(input);
        }

        // ساخت نقش جدید
        var role = new Role
        {
            Name = input.Name,
            DisplayName = input.DisplayName,
            Description = input.Description,
            IsSystemRole = false,
            CreatedDate = DateTime.Now
        };

        await _unitOfWork.Roles.AddAsync(role);
        await _unitOfWork.SaveChangesAsync();

        TempData["SuccessMessage"] = $"نقش {role.DisplayName} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/Roles/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var role = await _unitOfWork.Roles.GetByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        var input = new UpdateRoleDto
        {
            Id = role.Id,
            Name = role.Name,
            DisplayName = role.DisplayName,
            Description = role.Description
        };

        return View(input);
    }

    // POST: AdminArea/Roles/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateRoleDto input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var role = await _unitOfWork.Roles.GetByIdAsync(input.Id);
        if (role == null)
        {
            return NotFound();
        }

        // بررسی سیستمی نبودن نقش
        if (role.IsSystemRole)
        {
            TempData["ErrorMessage"] = "نقش‌های سیستمی قابل ویرایش نیستند";
            return RedirectToAction(nameof(Index));
        }

        // بررسی تکراری نبودن نام
        if (!await _unitOfWork.Roles.IsRoleNameUniqueAsync(input.Name, input.Id))
        {
            ModelState.AddModelError("Name", "این نام نقش قبلاً ثبت شده است");
            return View(input);
        }

        // به‌روزرسانی اطلاعات
        role.Name = input.Name;
        role.DisplayName = input.DisplayName;
        role.Description = input.Description;

        _unitOfWork.Roles.Update(role);
        await _unitOfWork.SaveChangesAsync();

        TempData["SuccessMessage"] = "اطلاعات نقش با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/Roles/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _unitOfWork.Roles.GetByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        // بررسی سیستمی نبودن نقش
        if (role.IsSystemRole)
        {
            TempData["ErrorMessage"] = "نقش‌های سیستمی قابل حذف نیستند";
            return RedirectToAction(nameof(Index));
        }

        // بررسی استفاده نشدن نقش
        if (role.UserRoles.Any())
        {
            TempData["ErrorMessage"] = "این نقش دارای کاربر است و قابل حذف نیست";
            return RedirectToAction(nameof(Index));
        }

        _unitOfWork.Roles.Delete(role);
        await _unitOfWork.SaveChangesAsync();

        TempData["SuccessMessage"] = $"نقش {role.DisplayName} با موفقیت حذف شد";
        return RedirectToAction(nameof(Index));
    }
}
