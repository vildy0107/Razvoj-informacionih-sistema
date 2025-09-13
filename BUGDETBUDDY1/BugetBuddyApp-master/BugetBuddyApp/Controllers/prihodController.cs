using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BugetBuddyApp.Data;
using BugetBuddyApp.Models;

namespace BugetBuddyApp.Controllers
{
    public class prihodController : Controller
    {
        private readonly ApplicationDbContext _context;

        public prihodController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: prihod
        public async Task<IActionResult> Index()
        {
            return View(await _context.prihod.ToListAsync());
        }

        // GET: prihod/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prihod = await _context.prihod
                .FirstOrDefaultAsync(m => m.prihodId == id);
            if (prihod == null)
            {
                return NotFound();
            }

            return View(prihod);
        }

        // GET: prihod/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: prihod/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("prihodId,Iznos,Opis,DatumPrihoda")] prihod prihod)
        {
            if (ModelState.IsValid)
            {
                _context.Add(prihod);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(prihod);
        }

        // GET: prihod/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prihod = await _context.prihod.FindAsync(id);
            if (prihod == null)
            {
                return NotFound();
            }
            return View(prihod);
        }

        // POST: prihod/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("prihodId,Iznos,Opis,DatumPrihoda")] prihod prihod)
        {
            if (id != prihod.prihodId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(prihod);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!prihodExists(prihod.prihodId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(prihod);
        }

        // GET: prihod/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prihod = await _context.prihod
                .FirstOrDefaultAsync(m => m.prihodId == id);
            if (prihod == null)
            {
                return NotFound();
            }

            return View(prihod);
        }

        // POST: prihod/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prihod = await _context.prihod.FindAsync(id);
            if (prihod != null)
            {
                _context.prihod.Remove(prihod);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool prihodExists(int id)
        {
            return _context.prihod.Any(e => e.prihodId == id);
        }
    }
}
