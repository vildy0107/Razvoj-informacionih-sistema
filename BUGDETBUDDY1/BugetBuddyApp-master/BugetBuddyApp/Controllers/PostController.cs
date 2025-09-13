using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;
using Microsoft.AspNetCore.Identity;
using System.Threading;
using ThreadModel = BugetBuddyApp.Models.Thread;

namespace BugetBuddyApp.Controllers
{
    public class PostController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PostController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int threadId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return RedirectToAction("Forum", "Home");
            }
            var post = new Post
            {
                Content = content,
                ThreadId = threadId,
                UserId = _userManager.GetUserId(User),
                CreatedAt = System.DateTime.Now
            };
            _context.Post.Add(post);
            await _context.SaveChangesAsync();
            return RedirectToAction("Forum", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, int threadId, string content)
        {
            var post = await _context.Post.FindAsync(id);
            if (post == null || post.UserId != _userManager.GetUserId(User))
                return Forbid();
            if (string.IsNullOrWhiteSpace(content))
            {
                return RedirectToAction("Forum", "Home", new { editPostId = id });
            }
            post.Content = content;
            await _context.SaveChangesAsync();
            return RedirectToAction("Forum", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.Post.FindAsync(id);
            if (post == null || post.UserId != _userManager.GetUserId(User))
                return Forbid();
            _context.Post.Remove(post);
            await _context.SaveChangesAsync();
            return RedirectToAction("Forum", "Home");
        }
    }
}
