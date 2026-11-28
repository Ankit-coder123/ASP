using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetRazorPagesBasics.Pages;

public class IndexModel : PageModel
{
    public string Greeting { get; private set; } = string.Empty;
    public DateTime ServerTime { get; private set; }

    // Runs when the page is requested with HTTP GET
    public void OnGet()
    {
        ServerTime = DateTime.Now;
        Greeting = ServerTime.Hour < 12 ? "Good morning!" : ServerTime.Hour < 17 ? "Good afternoon!" : "Good evening!";
    }
}
