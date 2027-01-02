using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonalSite.Pages.uk
{
    public class PublicationsModel : PageModel
    {
        public IActionResult OnGet()
        {
            return RedirectPermanent("/uk/Research");
        }
    }
}
