using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace Homework20_1__ASP.NET.Pages
{
    public class AboutModel : PageModel
    {
        public void OnGet()
        {
        }

        public IActionResult OnGetSwitchLayout(string layout)
        {
            Response.Cookies.Append("Layout", layout, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return RedirectToPage();
        }
    }
}
