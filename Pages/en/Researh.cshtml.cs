using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonalSite.Pages.en
{
    public class ResearhModel : PageModel
    {
        public IActionResult OnGet()
        {
            return RedirectPermanent("/en/Research");
        }
    }
}
