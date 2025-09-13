using Microsoft.AspNetCore.Mvc;
using BugetBuddyApp.Models;
using BugetBuddyApp.Data;
using System.Threading.Tasks;

namespace BugetBuddyApp.Controllers
{
    public class KalkulatorStednjeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KalkulatorStednjeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: KalkulatorStednje
        public IActionResult Index()
        {
            return View(new KalkulatorStednje());
        }

        // POST: KalkulatorStednje
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(KalkulatorStednje model)
        {
            if (ModelState.IsValid && model.BrojMjeseci > 0)
            {
                double preostaliIznos = model.CiljaniIznos - model.TrenutniSaldo;
                if (preostaliIznos < 0) preostaliIznos = 0;

                model.IznosPoMjesecu = preostaliIznos / model.BrojMjeseci;

                // Po želji možemo sačuvati kalkulaciju u bazu
                _context.Add(model);
                await _context.SaveChangesAsync();
            }
            else
            {
                model.IznosPoMjesecu = 0;
            }

            return View(model);
        }
    }
}
