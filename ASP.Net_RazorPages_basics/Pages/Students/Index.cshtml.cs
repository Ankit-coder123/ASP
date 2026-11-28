using AspNetRazorPagesBasics.Models;
using AspNetRazorPagesBasics.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetRazorPagesBasics.Pages.Students;

public class IndexModel : PageModel
{
    private readonly StudentService _service;

    // StudentService is injected by ASP.NET Core (registered in Program.cs)
    public IndexModel(StudentService service)
    {
        _service = service;
    }

    public List<Student> Students { get; private set; } = new();

    public void OnGet()
    {
        Students = _service.GetAll();
    }
}
