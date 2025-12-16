using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResnaWebServices.DataLayer.Services;

public class LogoutModel : PageModel
{
    private readonly AuditLogService _auditLogService;

    public LogoutModel(AuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var username = User.Identity?.Name ?? "Unknown";
        
        // ثبت لاگ خروج
        await _auditLogService.LogLogoutAsync(username);
        
        await HttpContext.SignOutAsync("CookieAuth");
        return RedirectToPage("/Login");
    }
}
