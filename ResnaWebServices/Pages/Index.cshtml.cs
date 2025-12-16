using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ResnaWebServices.Pages;

public class IndexModel : PageModel
{
    public IActionResult OnGet()
    {
        // ریدایرکت به Login
        return RedirectToPage("/Login");
    }
}
