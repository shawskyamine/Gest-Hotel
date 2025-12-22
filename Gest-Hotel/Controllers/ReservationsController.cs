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
    public class ReservationsController : Controller
    {
        private readonly GestionHotelContext _context;

        public ReservationsController(GestionHotelContext context)
        {
            _context = context;
        }

        // GET: Reservations
        public async Task<IActionResult> Index()
        {
            var gestionHotelContext = _context.Reservations.Include(r => r.ChambreNumeroNavigation).Include(r => r.Client).Include(r => r.SalleReunionNumeroNavigation).Include(r => r.TablerestaurantNumeroNavigation);
            return View(await gestionHotelContext.ToListAsync());
        }

        // GET: Reservations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.ChambreNumeroNavigation)
                .Include(r => r.Client)
                .Include(r => r.SalleReunionNumeroNavigation)
                .Include(r => r.TablerestaurantNumeroNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // GET: Reservations/Create
        public IActionResult Create()
        {
            ViewData["ChambreNumero"] = new SelectList(_context.Chambres, "Numero", "Numero");
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Id");
            ViewData["SalleReunionNumero"] = new SelectList(_context.SalleReunions, "Numero", "Numero");
            ViewData["TablerestaurantNumero"] = new SelectList(_context.Tablerestaurants, "Numero", "Numero");
            return View();
        }

        // POST: Reservations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NombrePersonnes,DateReservation,HeureDebut,TypeService,PrixTotal,Description,Duree,ClientId,ChambreNumero,TablerestaurantNumero,SalleReunionNumero")] Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ChambreNumero"] = new SelectList(_context.Chambres, "Numero", "Numero", reservation.ChambreNumero);
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Id", reservation.ClientId);
            ViewData["SalleReunionNumero"] = new SelectList(_context.SalleReunions, "Numero", "Numero", reservation.SalleReunionNumero);
            ViewData["TablerestaurantNumero"] = new SelectList(_context.Tablerestaurants, "Numero", "Numero", reservation.TablerestaurantNumero);
            return View(reservation);
        }

        // GET: Reservations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }
            ViewData["ChambreNumero"] = new SelectList(_context.Chambres, "Numero", "Numero", reservation.ChambreNumero);
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Id", reservation.ClientId);
            ViewData["SalleReunionNumero"] = new SelectList(_context.SalleReunions, "Numero", "Numero", reservation.SalleReunionNumero);
            ViewData["TablerestaurantNumero"] = new SelectList(_context.Tablerestaurants, "Numero", "Numero", reservation.TablerestaurantNumero);
            return View(reservation);
        }

        // POST: Reservations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombrePersonnes,DateReservation,HeureDebut,TypeService,PrixTotal,Description,Duree,ClientId,ChambreNumero,TablerestaurantNumero,SalleReunionNumero")] Reservation reservation)
        {
            if (id != reservation.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Id))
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
            ViewData["ChambreNumero"] = new SelectList(_context.Chambres, "Numero", "Numero", reservation.ChambreNumero);
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Id", reservation.ClientId);
            ViewData["SalleReunionNumero"] = new SelectList(_context.SalleReunions, "Numero", "Numero", reservation.SalleReunionNumero);
            ViewData["TablerestaurantNumero"] = new SelectList(_context.Tablerestaurants, "Numero", "Numero", reservation.TablerestaurantNumero);
            return View(reservation);
        }

        // GET: Reservations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.ChambreNumeroNavigation)
                .Include(r => r.Client)
                .Include(r => r.SalleReunionNumeroNavigation)
                .Include(r => r.TablerestaurantNumeroNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // POST: Reservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.Id == id);
        }
    }
}
