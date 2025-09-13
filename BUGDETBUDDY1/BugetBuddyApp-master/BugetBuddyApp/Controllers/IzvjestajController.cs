using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;

namespace BugetBuddyApp.Controllers
{
    public class IzvjestajController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IzvjestajController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Izvjestaj
        public async Task<IActionResult> Index()
        {
            // Dohvat svih prihoda i troškova
            var prihodi = await _context.prihod.ToListAsync();
            var troskovi = await _context.Trosak.Include(t => t.Kategorija).ToListAsync();

            // Grupisanje po godini i mjesecu
            var izvjestaji = prihodi
                .GroupBy(p => new { p.DatumPrihoda.Year, p.DatumPrihoda.Month })
                .Select(g => new Izvjestaj
                {
                    Godina = g.Key.Year,
                    Mjesec = g.Key.Month,
                    UkupniPrihod = g.Sum(p => p.Iznos),
                    UkupniTrosak = troskovi
                        .Where(t => t.DatumTroska.Year == g.Key.Year && t.DatumTroska.Month == g.Key.Month)
                        .Sum(t => t.Iznos)
                })
                .OrderByDescending(x => x.Godina)
                .ThenByDescending(x => x.Mjesec)
                .ToList();

            var model = new IzvjestajViewModel
            {
                MjesecniIzvjestaji = izvjestaji
            };

            return View(model);
        }
    }
}
