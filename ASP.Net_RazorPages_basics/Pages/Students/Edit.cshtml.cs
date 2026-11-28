using AspNetRazorPagesBasics.Models;
using AspNetRazorPagesBasics.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetRazorPagesBasics.Pages.Students;

public class EditModel : PageModel
{
    private readonly StudentService _service;

    public EditModel(StudentService service)
    {
        _service = service;
    }

    [BindProperty]
    public Student Student { get; set; } = new();

    // 'id' comes from the route: /Students/Edit/2
    public IActionResult OnGet(int id)
    {
        var student = _service.GetById(id);
        if (student == null) return NotFound();

        Student = student;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!_service.Update(Student)) return NotFound();

        TempData["Message"] = $"Student '{Student.Name}' was updated.";
        return RedirectToPage("Index");
    }
}
