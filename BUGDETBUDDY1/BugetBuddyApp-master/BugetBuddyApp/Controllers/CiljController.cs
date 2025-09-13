using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;

namespace BugetBuddyApp.Controllers
{
    public class CiljController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CiljController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cilj/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cilj = await _context.Cilj.FindAsync(id);
            if (cilj == null) return NotFound();

            return View(cilj);
        }

        // POST: Cilj/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CiljId,Naziv,Iznos,TrenutniNapredak")] Cilj cilj)
        {
            if (id != cilj.CiljId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cilj);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CiljExists(cilj.CiljId)) return NotFound();
                    else throw;
                }
                return RedirectToAction("Index", "Budzet");
            }
            return View(cilj);
        }

        private bool CiljExists(int id)
        {
            return _context.Cilj.Any(e => e.CiljId == id);
        }
    }
}
