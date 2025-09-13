using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;

namespace BugetBuddyApp.Controllers
{
    public class PlaniraniTrosakController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlaniraniTrosakController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PlaniraniTrosak/Create
        public IActionResult Create()
        {
            ViewBag.kategorijaId = new SelectList(_context.kategorija, "kategorijaId", "Naziv");
            return View();
        }

        // POST: PlaniraniTrosak/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Iznos,Opis,DatumTroska,kategorijaId")] PlaniraniTrosak planiraniTrosak)
        {
            if (ModelState.IsValid)
            {
                _context.Add(planiraniTrosak);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Budzet");
            }
            ViewBag.kategorijaId = new SelectList(_context.kategorija, "kategorijaId", "Naziv", planiraniTrosak.kategorijaId);
            return View(planiraniTrosak);
        }

        // GET: PlaniraniTrosak/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var planiraniTrosak = await _context.PlaniraniTrosak.FindAsync(id);
            if (planiraniTrosak == null) return NotFound();

            ViewBag.kategorijaId = new SelectList(_context.kategorija, "kategorijaId", "Naziv", planiraniTrosak.kategorijaId);
            return View(planiraniTrosak);
        }

        // POST: PlaniraniTrosak/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PlaniraniTrosakId,Iznos,Opis,DatumTroska,kategorijaId")] PlaniraniTrosak planiraniTrosak)
        {
            if (id != planiraniTrosak.PlaniraniTrosakId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(planiraniTrosak);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index", "Budzet");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.PlaniraniTrosak.Any(e => e.PlaniraniTrosakId == planiraniTrosak.PlaniraniTrosakId)) return NotFound();
                    else throw;
                }
            }
            ViewBag.kategorijaId = new SelectList(_context.kategorija, "kategorijaId", "Naziv", planiraniTrosak.kategorijaId);
            return View(planiraniTrosak);
        }

        // GET: PlaniraniTrosak/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var planiraniTrosak = await _context.PlaniraniTrosak
                .Include(p => p.Kategorija)
                .FirstOrDefaultAsync(m => m.PlaniraniTrosakId == id);
            if (planiraniTrosak == null) return NotFound();

            return View(planiraniTrosak);
        }

        // POST: PlaniraniTrosak/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var planiraniTrosak = await _context.PlaniraniTrosak.FindAsync(id);
            if (planiraniTrosak != null)
            {
                _context.PlaniraniTrosak.Remove(planiraniTrosak);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Budzet");
        }
    }
}
