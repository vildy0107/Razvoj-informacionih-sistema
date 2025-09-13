using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;
using System.Collections.Generic;

namespace BugetBuddyApp.Controllers
{
    public class TrendController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrendController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var troskovi = await _context.Trosak.ToListAsync();

            var trendovi = troskovi
                .GroupBy(t => new { t.DatumTroska.Year, t.DatumTroska.Month })
                .Select(g => new Trend
                {
                    Godina = g.Key.Year,
                    Mjesec = g.Key.Month,
                    UkupniTrosak = (decimal)g.Sum(t => t.Iznos)
                })
                .OrderBy(x => x.Godina)
                .ThenBy(x => x.Mjesec)
                .ToList();

            // Izračun promjene u odnosu na prethodni mjesec
            decimal? prethodni = null;
            foreach (var t in trendovi)
            {
                if (prethodni.HasValue)
                {
                    t.Promjena = t.UkupniTrosak - prethodni.Value;
                }
                else
                {
                    t.Promjena = 0; // prvi mjesec nema prethodni
                }
                prethodni = t.UkupniTrosak;
            }

            return View(trendovi);
        }
    }
}
