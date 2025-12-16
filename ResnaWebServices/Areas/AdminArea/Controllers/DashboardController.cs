using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class DashboardController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new DashboardViewModel
        {
            TotalUsers = await _unitOfWork.Users.CountAsync(),
            ActiveUsers = await _unitOfWork.Users.CountAsync(u => u.Status == UserStatus.Active),
            TotalRoles = await _unitOfWork.Roles.CountAsync(),
            OnlineUsers = 0 // می‌تونید با SignalR محاسبه کنید
        };

        // دریافت آخرین 5 کاربر
        var users = await _unitOfWork.Users.GetAllAsync();
        viewModel.RecentUsers = users
            .OrderByDescending(u => u.CreatedDate)
            .Take(5)
            .Select(u => new UserViewModel
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Status = u.Status,
                CreatedDate = u.CreatedDate,
                Roles = u.UserRoles.Select(ur => ur.Role.DisplayName).ToList()
            })
            .ToList();

        return View(viewModel);
    }
}
