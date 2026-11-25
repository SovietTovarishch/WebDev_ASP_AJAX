using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AjaxDemo.Models;
using AjaxDemo.Data;

namespace AjaxDemo.Pages;

public class ResumeModel : PageModel {
    private readonly ApplicationDbContext _context;
    public ResumesModel(ApplicationDbContext context)
    {
        _context = context;
    }
    public Student? Resume { get; set; } = null;
    public IActionResult OnGet(int id) 
    {
        Resume = CreateResumeModel.Students
        .FirstOrDefault(student => student.Id == id);
        if (Resume == null) 
        {
            return NotFound();
        }
        return Page();
    }
}