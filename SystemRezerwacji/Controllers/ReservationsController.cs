
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SystemRezerwacji.Data;
using SystemRezerwacji.Models;

public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReservationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Reservations
    public async Task<IActionResult> Index()
    {
        var reservations = await _context.Reservations
            .Include(r => r.AccommodationUnit)
            .ToListAsync();

        return View(reservations);
    }

    // GET: RESERVATIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(m => m.Id == id);
        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    // GET: Reservations/Create
    public IActionResult Create(int? AccommodationUnitId)
    {
        if (AccommodationUnitId.HasValue)
        {
            var unit = _context.AccommodationUnits.FirstOrDefault(u => u.Id == AccommodationUnitId.Value);
            ViewBag.PricePerNight = unit != null ? unit.PricePerNight : 0;

            var defaultReservation = new Reservation
            {
                AccommodationUnitId = AccommodationUnitId.Value,
                AccommodationUnit = unit,
                StartDate = DateTime.Today,              
                EndDate = DateTime.Today.AddDays(1)      
            };

            ViewData["AccommodationUnitId"] = new SelectList(_context.AccommodationUnits, "Id", "Name", AccommodationUnitId.Value);
            return View(defaultReservation);
        }

        ViewBag.PricePerNight = 0;
        ViewData["AccommodationUnitId"] = new SelectList(_context.AccommodationUnits, "Id", "Name");
        return View();
    }

    // POST: RESERVATIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,AccommodationUnitId,GuestFirstName,GuestLastName,GuestEmail,GuestPhone,StartDate,EndDate")] Reservation reservation)
    {
        reservation.Status = ReservationStatus.Pending;
        reservation.CreatedAt = DateTime.Now;

        if (ModelState.IsValid)
        {
            var unit = await _context.AccommodationUnits.FindAsync(reservation.AccommodationUnitId);

            if (unit != null)
            {
                int days = (reservation.EndDate.Date - reservation.StartDate.Date).Days;

                if (days <= 0)
                {
                    ModelState.AddModelError("", "Data wymeldowania musi być późniejsza niż data zameldowania.");
                }
                else
                {
                    reservation.TotalPrice = days * unit.PricePerNight;

                    _context.Add(reservation);
                    await _context.SaveChangesAsync();

                    TempData["ReservationSuccess"] = "Rezerwacja została złożona pomyślnie!";
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                ModelState.AddModelError("", "Wybrany obiekt noclegowy nie istnieje.");
            }
        }

        reservation.AccommodationUnit = await _context.AccommodationUnits.FindAsync(reservation.AccommodationUnitId);

        ViewBag.PricePerNight = reservation.AccommodationUnit != null ? reservation.AccommodationUnit.PricePerNight : 0;

        ViewData["AccommodationUnitId"] = new SelectList(_context.AccommodationUnits, "Id", "Name", reservation.AccommodationUnitId);
        return View(reservation);
    }

    // GET: RESERVATIONS/Edit/5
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
        return View(reservation);
    }

    // POST: RESERVATIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,AccommodationUnitId,AccommodationUnit,GuestFirstName,GuestLastName,GuestEmail,GuestPhone,StartDate,EndDate,TotalPrice,Status,CreatedAt")] Reservation reservation)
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
        return View(reservation);
    }

    // GET: RESERVATIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(m => m.Id == id);
        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    // POST: RESERVATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation != null)
        {
            _context.Reservations.Remove(reservation);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ReservationExists(int? id)
    {
        return _context.Reservations.Any(e => e.Id == id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, SystemRezerwacji.Models.ReservationStatus newStatus)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }

        reservation.Status = newStatus;
        await _context.SaveChangesAsync();

        string statusPl = newStatus == SystemRezerwacji.Models.ReservationStatus.Confirmed ? "Zatwierdzona" : "Odrzucona";
        TempData["ReservationSuccess"] = $"Pomyślnie zmieniono status rezerwacji na: {statusPl}.";

        return RedirectToAction(nameof(Index));
    }
}
