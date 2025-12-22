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
    public class SalleReunionsController : Controller
    {
        private readonly GestionHotelContext _context;

        public SalleReunionsController(GestionHotelContext context)
        {
            _context = context;
        }

        // GET: SalleReunions
        public async Task<IActionResult> Index()
        {
            return View(await _context.SalleReunions.ToListAsync());
        }

        // GET: SalleReunions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salleReunion = await _context.SalleReunions
                .FirstOrDefaultAsync(m => m.Numero == id);
            if (salleReunion == null)
            {
                return NotFound();
            }

            return View(salleReunion);
        }

        // GET: SalleReunions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SalleReunions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Numero,Nom,Surface,Capacite,Etat")] SalleReunion salleReunion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(salleReunion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(salleReunion);
        }

        // GET: SalleReunions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salleReunion = await _context.SalleReunions.FindAsync(id);
            if (salleReunion == null)
            {
                return NotFound();
            }
            return View(salleReunion);
        }

        // POST: SalleReunions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Numero,Nom,Surface,Capacite,Etat")] SalleReunion salleReunion)
        {
            if (id != salleReunion.Numero)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(salleReunion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SalleReunionExists(salleReunion.Numero))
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
            return View(salleReunion);
        }

        // GET: SalleReunions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salleReunion = await _context.SalleReunions
                .FirstOrDefaultAsync(m => m.Numero == id);
            if (salleReunion == null)
            {
                return NotFound();
            }

            return View(salleReunion);
        }

        // POST: SalleReunions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var salleReunion = await _context.SalleReunions.FindAsync(id);
            if (salleReunion != null)
            {
                _context.SalleReunions.Remove(salleReunion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SalleReunionExists(int id)
        {
            return _context.SalleReunions.Any(e => e.Numero == id);
        }
    }
}
