using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetRazorPagesBasics.Pages;

public class AboutModel : PageModel
{
    public List<string> Topics { get; } = new()
    {
        "Pages and PageModels",
        "Routing",
        "Model binding",
        "Validation with data annotations",
        "Dependency injection",
        "Layouts and partial views"
    };

    public void OnGet() { }
}
