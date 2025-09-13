using BugetBuddyApp.Data;
using BugetBuddyApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace BugetBuddyApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Forum()
        {
            var threads = _context.Thread
                .Include(t => t.User)
                .Include(t => t.Posts)
                .ThenInclude(p => p.User)
                .ToList();
            return View(threads);
        }

        public async Task<IActionResult> KorisnikPanel()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !(await _userManager.IsInRoleAsync(user, "Admin")))
                return Redirect("/");
            var users = _userManager.Users.ToList();
            var userRoles = new Dictionary<string, string>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userRoles[u.Id] = roles.FirstOrDefault() ?? "Korisnik";
            }
            ViewBag.CurrentUserId = user.Id;
            ViewBag.UserRoles = userRoles;
            ViewBag.AllRoles = _roleManager.Roles.Select(r => r.Name).ToList();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PromeniRolu(string userId, string novaRola)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !(await _userManager.IsInRoleAsync(user, "Admin")))
                return Redirect("/");
            if (user.Id == userId)
                return RedirectToAction("KorisnikPanel");
            var targetUser = await _userManager.FindByIdAsync(userId);
            if (targetUser == null)
                return RedirectToAction("KorisnikPanel");
            var currentRoles = await _userManager.GetRolesAsync(targetUser);
            await _userManager.RemoveFromRolesAsync(targetUser, currentRoles);
            if (!string.IsNullOrEmpty(novaRola))
                await _userManager.AddToRoleAsync(targetUser, novaRola);
            return RedirectToAction("KorisnikPanel");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
