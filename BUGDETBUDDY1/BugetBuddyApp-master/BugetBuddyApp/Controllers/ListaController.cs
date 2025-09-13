using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace BugetBuddyApp.Controllers
{
    public class ListaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ListaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Lista - prikaz svih lista sa stavkama
        public async Task<IActionResult> Index()
        {
            var liste = await _context.Lista
                .Include(l => l.Stavke.Where(s => !s.Zavrseno)) // prikaz samo aktivnih stavki
                .ToListAsync();

            return View(liste);
        }

        // POST: Kreiranje nove liste
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Lista lista)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lista);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Dodavanje stavke u listu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DodajStavku(Stavka stavka)
        {
            if (ModelState.IsValid)
            {
                _context.Add(stavka);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Označavanje stavke kao završene
        [HttpPost]
        public async Task<IActionResult> OznaciZavrseno(int id)
        {
            var stavka = await _context.Stavka.FindAsync(id);
            if (stavka != null)
            {
                stavka.Zavrseno = true;
                _context.Update(stavka);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
