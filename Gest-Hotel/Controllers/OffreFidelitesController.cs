using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Gest_Hotel.Models;

namespace Gest_Hotel.Controllers
{
    public class OffreFidelitesController : Controller
    {
        private readonly GestionHotelContext _context;

        public OffreFidelitesController(GestionHotelContext context)
        {
            _context = context;
        }

        // GET: OffreFidelites
        public async Task<IActionResult> Index()
        {
            var gestionHotelContext = _context.OffreFidelites.Include(o => o.Administrateur);
            return View(await gestionHotelContext.ToListAsync());
        }

        // GET: OffreFidelites/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreFidelite = await _context.OffreFidelites
                .Include(o => o.Administrateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (offreFidelite == null)
            {
                return NotFound();
            }

            return View(offreFidelite);
        }

        // GET: OffreFidelites/Create
        public IActionResult Create()
        {
            ViewData["AdministrateurId"] = new SelectList(_context.Administrateurs, "Id", "Id");
            return View();
        }

        // POST: OffreFidelites/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NomOffre,Description,Photo,Reduction,AdministrateurId")] OffreFidelite offreFidelite)
        {
            if (ModelState.IsValid)
            {
                _context.Add(offreFidelite);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AdministrateurId"] = new SelectList(_context.Administrateurs, "Id", "Id", offreFidelite.AdministrateurId);
            return View(offreFidelite);
        }

        // GET: OffreFidelites/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreFidelite = await _context.OffreFidelites.FindAsync(id);
            if (offreFidelite == null)
            {
                return NotFound();
            }
            ViewData["AdministrateurId"] = new SelectList(_context.Administrateurs, "Id", "Id", offreFidelite.AdministrateurId);
            return View(offreFidelite);
        }

        // POST: OffreFidelites/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NomOffre,Description,Photo,Reduction,AdministrateurId")] OffreFidelite offreFidelite)
        {
            if (id != offreFidelite.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(offreFidelite);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OffreFideliteExists(offreFidelite.Id))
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
            ViewData["AdministrateurId"] = new SelectList(_context.Administrateurs, "Id", "Id", offreFidelite.AdministrateurId);
            return View(offreFidelite);
        }

        // GET: OffreFidelites/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreFidelite = await _context.OffreFidelites
                .Include(o => o.Administrateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (offreFidelite == null)
            {
                return NotFound();
            }

            return View(offreFidelite);
        }

        // POST: OffreFidelites/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var offreFidelite = await _context.OffreFidelites.FindAsync(id);
            if (offreFidelite != null)
            {
                _context.OffreFidelites.Remove(offreFidelite);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OffreFideliteExists(int id)
        {
            return _context.OffreFidelites.Any(e => e.Id == id);
        }
    }
}
