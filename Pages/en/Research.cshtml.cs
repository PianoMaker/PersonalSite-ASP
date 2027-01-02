using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalSite.Data;

namespace PersonalSite.Pages.en
{
    public class ResearchModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ResearchModel> _logger;

        public ResearchModel(IWebHostEnvironment environment, ILogger<ResearchModel> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public List<Work> Works { get; set; } = new();

        public void OnGet()
        {
            var path = Path.Combine(
                _environment.ContentRootPath,
                "Data",
                "works.json"
            );

            var allWorks = Data.Data.GetDataFromJson(path);
            Works = allWorks
                .Where(w => w.Section == "research" && w.Subsection == "articles-en")
                .ToList();

            _logger.LogInformation("Loaded English research publications: {Count}", Works.Count);
        }
    }
}
