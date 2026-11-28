using AspNetRazorPagesBasics.Models;
using AspNetRazorPagesBasics.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetRazorPagesBasics.Pages.Students;

public class CreateModel : PageModel
{
    private readonly StudentService _service;

    public CreateModel(StudentService service)
    {
        _service = service;
    }

    [BindProperty]
    public Student Student { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _service.Add(Student);
        TempData["Message"] = $"Student '{Student.Name}' was added.";
        return RedirectToPage("Index");
    }
}
