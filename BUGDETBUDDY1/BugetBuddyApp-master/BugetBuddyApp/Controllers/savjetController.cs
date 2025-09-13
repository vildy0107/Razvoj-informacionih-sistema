using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;

public class savjetController : Controller
{
    private readonly ApplicationDbContext _context;

    public savjetController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var sviSavjeti = await _context.savjet.ToListAsync();

      
        var random = new Random();
        var randomSavjeti = sviSavjeti.OrderBy(x => random.Next()).Take(5).ToList();

        return View(randomSavjeti);
    }
}
