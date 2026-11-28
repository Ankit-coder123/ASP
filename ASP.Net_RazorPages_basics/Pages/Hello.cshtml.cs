using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetRazorPagesBasics.Pages;

public class HelloModel : PageModel
{
    public string? Name { get; private set; }
    public int Times { get; private set; } = 1;

    // 'name' comes from the route, 'times' from the query string
    public void OnGet(string? name, int? times)
    {
        Name = name;
        Times = Math.Clamp(times ?? 1, 1, 10);
    }
}
