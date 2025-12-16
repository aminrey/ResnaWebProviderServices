using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.Areas.CustomerArea.Controllers;

[Area("CustomerArea")]
[Authorize]
public class DashboardController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: CustomerArea/Dashboard
    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        
        if (user == null)
        {
            return RedirectToPage("/Logout");
        }

        ViewBag.FullName = user.FullName;
        ViewBag.Username = user.Username;
        ViewBag.Email = user.Email;

        return View();
    }
}
