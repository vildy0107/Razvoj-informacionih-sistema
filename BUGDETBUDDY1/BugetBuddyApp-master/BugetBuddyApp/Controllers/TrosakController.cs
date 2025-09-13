using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;

namespace BugetBuddyApp.Controllers
{
    public class TrosakController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrosakController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Trosak
        public async Task<IActionResult> Index()
        {
            var troskovi = _context.Trosak.Include(t => t.Kategorija);
            return View(await troskovi.ToListAsync());
        }

        // GET: Trosak/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var Trosak = await _context.Trosak
                .Include(t => t.Kategorija)
                .FirstOrDefaultAsync(m => m.TrosakId == id);

            if (Trosak == null) return NotFound();

            return View(Trosak);
        }

        // GET: Trosak/Create
        public IActionResult Create()
        {
            ViewData["kategorijaId"] = new SelectList(_context.kategorija, "kategorijaId", "Naziv");
            return View();
        }

        // POST: Trosak/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TrosakId,Iznos,Opis,DatumTroska,kategorijaId")] Trosak Trosak)
        {
            if (ModelState.IsValid)
            {
                _context.Add(Trosak);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["kategorijaId"] = new SelectList(_context.kategorija, "kategorijaId", "Naziv", Trosak.kategorijaId);
            return View(Trosak);
        }

        // GET: Trosak/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var Trosak = await _context.Trosak.FindAsync(id);
            if (Trosak == null) return NotFound();

            ViewData["kategorijaId"] = new SelectList(_context.kategorija, "kategorijaId", "Naziv", Trosak.kategorijaId);
            return View(Trosak);
        }

        // POST: Trosak/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TrosakId,Iznos,Opis,DatumTroska,kategorijaId")] Trosak Trosak)
        {
            if (id != Trosak.TrosakId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(Trosak);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrosakExists(Trosak.TrosakId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["kategorijaId"] = new SelectList(_context.kategorija, "kategorijaId", "Naziv", Trosak.kategorijaId);
            return View(Trosak);
        }

        // GET: Trosak/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var Trosak = await _context.Trosak
                .Include(t => t.Kategorija)
                .FirstOrDefaultAsync(m => m.TrosakId == id);

            if (Trosak == null) return NotFound();

            return View(Trosak);
        }

        // POST: Trosak/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var Trosak = await _context.Trosak.FindAsync(id);
            if (Trosak != null)
            {
                _context.Trosak.Remove(Trosak);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrosakExists(int id)
        {
            return _context.Trosak.Any(e => e.TrosakId == id);
        }
    }
}
