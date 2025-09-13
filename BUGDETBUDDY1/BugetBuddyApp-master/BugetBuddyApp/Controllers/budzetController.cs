using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;

namespace BugetBuddyApp.Controllers
{
    public class BudzetController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BudzetController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Budzet
        public async Task<IActionResult> Index()
        {
            var prihodi = await _context.prihod.ToListAsync();
            var troskovi = await _context.Trosak.Include(t => t.Kategorija).ToListAsync();
            var planiraniTroskovi = await _context.PlaniraniTrosak.Include(p => p.Kategorija).ToListAsync();

            double ukupniPrihod = prihodi.Sum(p => p.Iznos);
            double ukupniTrosak = troskovi.Sum(t => t.Iznos);
            double saldo = ukupniPrihod - ukupniTrosak;
            double ukupniPlaniraniTrosak = planiraniTroskovi.Sum(p => p.Iznos);

            var troskoviPoKategoriji = troskovi
                .GroupBy(t => t.Kategorija.Naziv)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Iznos));

            var planiraniTroskoviPoKategoriji = planiraniTroskovi
                .GroupBy(p => p.Kategorija.Naziv)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Iznos));

            var cilj = await _context.Cilj.FirstOrDefaultAsync();
            if (cilj != null)
            {
                cilj.TrenutniNapredak = saldo;
                _context.Update(cilj);
                await _context.SaveChangesAsync();
            }

            var model = new BudzetViewModel
            {
                UkupniPrihod = ukupniPrihod,
                UkupniTrosak = ukupniTrosak,
                Saldo = saldo,
                TroskoviPoKategoriji = troskoviPoKategoriji,
                TrenutniCilj = cilj,
                UkupniPlaniraniTrosak = ukupniPlaniraniTrosak,
                PlaniraniTroskoviPoKategoriji = planiraniTroskoviPoKategoriji
            };

            return View(model);
        }
    }
}
