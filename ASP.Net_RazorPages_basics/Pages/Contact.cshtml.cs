using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetRazorPagesBasics.Pages;

public class ContactModel : PageModel
{
    // [BindProperty] fills this object from the submitted form
    [BindProperty]
    public ContactForm Form { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();      // redisplay the form with validation messages
        }

        // TempData survives one redirect, so we can show a message after the POST
        TempData["Message"] = $"Thanks {Form.Name}, your message was received.";
        return RedirectToPage();    // Post-Redirect-Get pattern
    }

    public class ContactForm
    {
        [Required(ErrorMessage = "Please enter your name")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please write a message")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Message must be 5 to 500 characters")]
        public string Message { get; set; } = string.Empty;
    }
}
