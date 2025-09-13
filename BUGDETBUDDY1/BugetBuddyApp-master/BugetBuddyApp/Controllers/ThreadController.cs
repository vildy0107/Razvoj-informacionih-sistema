using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;
using Microsoft.AspNetCore.Identity;
using System.Threading;
using System.Security.Claims;
using ThreadModel = BugetBuddyApp.Models.Thread;

namespace BugetBuddyApp.Controllers
{
    public class ThreadController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ThreadController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var threads = await _context.Thread.Include(t => t.User).ToListAsync();
            return View(threads);
        }

        public async Task<IActionResult> Create()
        {
            if (!User.Identity.IsAuthenticated || !(await _userManager.IsInRoleAsync(await _userManager.GetUserAsync(User), "Vip")))
            {
                return Forbid();
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ThreadModel thread)
        {
            var korisnikID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!User.Identity.IsAuthenticated || !(await _userManager.IsInRoleAsync(await _userManager.GetUserAsync(User), "Vip")))
            {
                return Forbid();
            }
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                ViewBag.ModelStateErrors = "Nije moguće pronaći korisnika.";
                return View(thread);
            }
            if (ModelState.IsValid)
            {
                thread.UserId = korisnikID;
                thread.CreatedAt = System.DateTime.Now;
                _context.Add(thread);
                await _context.SaveChangesAsync();
                return RedirectToAction("Forum", "Home");
            }
            ViewBag.ModelStateErrors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return View(thread);
        }

        public async Task<IActionResult> Details(int id)
        {
            var thread = await _context.Thread.Include(t => t.User).Include(t => t.Posts).ThenInclude(p => p.User).FirstOrDefaultAsync(t => t.Id == id);
            if (thread == null) return NotFound();
            return View(thread);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thread = await _context.Thread.FindAsync(id);
            if (thread == null)
            {
                return NotFound();
            }
            return View(thread);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ThreadModel thread)
        {
            var existingThread = await _context.Thread.FindAsync(id);
            if (existingThread == null || existingThread.UserId != _userManager.GetUserId(User))
                return Forbid();
            if (ModelState.IsValid)
            {
                existingThread.Title = thread.Title;
                existingThread.Content = thread.Content;
                await _context.SaveChangesAsync();
                return RedirectToAction("Forum", "Home");
            }
            return View(thread);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var thread = await _context.Thread.Include(t => t.Posts).FirstOrDefaultAsync(t => t.Id == id);
            if (thread == null || thread.UserId != _userManager.GetUserId(User))
                return Forbid();
            if (thread.Posts != null)
                _context.Post.RemoveRange(thread.Posts);
            _context.Thread.Remove(thread);
            await _context.SaveChangesAsync();
                return RedirectToAction("Forum", "Home");
        }
    }
}
