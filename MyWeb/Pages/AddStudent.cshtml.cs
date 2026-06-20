using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyWeb.Data;
using MyWeb.Models;

namespace MyWeb.Pages
{
    public class AddStudentModel : PageModel
    {
        private readonly AppDbContext _context;

        public AddStudentModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Student Student { get; set; } = new Student();

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();
            _context.Students.Add(Student);
            _context.SaveChanges();
            return RedirectToPage("Index");
        }
    }
}
