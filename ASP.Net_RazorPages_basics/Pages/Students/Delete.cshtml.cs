using AspNetRazorPagesBasics.Models;
using AspNetRazorPagesBasics.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetRazorPagesBasics.Pages.Students;

public class DeleteModel : PageModel
{
    private readonly StudentService _service;

    public DeleteModel(StudentService service)
    {
        _service = service;
    }

    public Student Student { get; private set; } = new();

    public IActionResult OnGet(int id)
    {
        var student = _service.GetById(id);
        if (student == null) return NotFound();

        Student = student;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        var student = _service.GetById(id);
        if (student == null) return NotFound();

        _service.Delete(id);
        TempData["Message"] = $"Student '{student.Name}' was deleted.";
        return RedirectToPage("Index");
    }
}
