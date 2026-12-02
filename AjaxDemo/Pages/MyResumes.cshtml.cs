using AjaxDemo.Models;
using AjaxDemo.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxDemo.Pages;
[Authorize]
public class MyResumesModel : PageModel 
{
    private readonly ApplicationDbContext _context;
    public MyResumesModel(ApplicationDbContext context)
    {
        _context = context;
    }
    public List<Student> Students { get; set; } = new();
    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Students = await _context.Students
            .AsNoTracking()
            .Where(student => student.UserId == userId)
            .OrderByDescending(student => student.Id)
            .ToListAsync();
    }

}