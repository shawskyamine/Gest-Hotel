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
    public class TablerestaurantsController : Controller
    {
        private readonly GestionHotelContext _context;

        public TablerestaurantsController(GestionHotelContext context)
        {
            _context = context;
        }

        // GET: Tablerestaurants
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tablerestaurants.ToListAsync());
        }

        // GET: Tablerestaurants/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tablerestaurant = await _context.Tablerestaurants
                .FirstOrDefaultAsync(m => m.Numero == id);
            if (tablerestaurant == null)
            {
                return NotFound();
            }

            return View(tablerestaurant);
        }

        // GET: Tablerestaurants/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tablerestaurants/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Numero,Capacite,Etat")] Tablerestaurant tablerestaurant)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tablerestaurant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tablerestaurant);
        }

        // GET: Tablerestaurants/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tablerestaurant = await _context.Tablerestaurants.FindAsync(id);
            if (tablerestaurant == null)
            {
                return NotFound();
            }
            return View(tablerestaurant);
        }

        // POST: Tablerestaurants/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Numero,Capacite,Etat")] Tablerestaurant tablerestaurant)
        {
            if (id != tablerestaurant.Numero)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tablerestaurant);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TablerestaurantExists(tablerestaurant.Numero))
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
            return View(tablerestaurant);
        }

        // GET: Tablerestaurants/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tablerestaurant = await _context.Tablerestaurants
                .FirstOrDefaultAsync(m => m.Numero == id);
            if (tablerestaurant == null)
            {
                return NotFound();
            }

            return View(tablerestaurant);
        }

        // POST: Tablerestaurants/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tablerestaurant = await _context.Tablerestaurants.FindAsync(id);
            if (tablerestaurant != null)
            {
                _context.Tablerestaurants.Remove(tablerestaurant);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TablerestaurantExists(int id)
        {
            return _context.Tablerestaurants.Any(e => e.Numero == id);
        }
    }
}
