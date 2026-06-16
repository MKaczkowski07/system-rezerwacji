
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRezerwacji.Models;
using SystemRezerwacji.Data;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public class AccommodationUnitsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccommodationUnitsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ACCOMMODATIONUNITS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.AccommodationUnits.ToListAsync());
    }

    // GET: ACCOMMODATIONUNITS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var accommodationunit = await _context.AccommodationUnits
            .FirstOrDefaultAsync(m => m.Id == id);
        if (accommodationunit == null)
        {
            return NotFound();
        }

        return View(accommodationunit);
    }

    // GET: ACCOMMODATIONUNITS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ACCOMMODATIONUNITS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Description,ShortDescription,Type,Capacity,PricePerNight,ImageUrl,InteriorImage1Url,InteriorImage2Url,IsActive")] AccommodationUnit accommodationunit)
    {
        if (ModelState.IsValid)
        {
            _context.Add(accommodationunit);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Pomyślnie dodano nowy obiekt!";
            return RedirectToAction(nameof(Index));
        }
        return View(accommodationunit);
    }

    // GET: ACCOMMODATIONUNITS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var accommodationunit = await _context.AccommodationUnits.FindAsync(id);
        if (accommodationunit == null)
        {
            return NotFound();
        }
        return View(accommodationunit);
    }

    // POST: ACCOMMODATIONUNITS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,ShortDescription,Type,Capacity,PricePerNight,ImageUrl,InteriorImage1Url,InteriorImage2Url,IsActive")] AccommodationUnit accommodationunit)
    {
        if (id != accommodationunit.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(accommodationunit);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AccommodationUnitExists(accommodationunit.Id))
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
        return View(accommodationunit);
    }

    // GET: ACCOMMODATIONUNITS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var accommodationunit = await _context.AccommodationUnits
            .FirstOrDefaultAsync(m => m.Id == id);
        if (accommodationunit == null)
        {
            return NotFound();
        }

        return View(accommodationunit);
    }

    // POST: AccommodationUnits/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        bool hasReservations = await _context.Reservations.AnyAsync(r => r.AccommodationUnitId == id);

        if (hasReservations)
        {
            TempData["ErrorMessage"] = "Zablokowano: Nie można usunąć tego obiektu, ponieważ posiada historię rezerwacji. Zamiast tego edytuj go i zmień status na 'Nieaktywny'.";
            return RedirectToAction(nameof(Index));
        }

        var accommodationUnit = await _context.AccommodationUnits.FindAsync(id);
        if (accommodationUnit != null)
        {
            _context.AccommodationUnits.Remove(accommodationUnit);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Obiekt został pomyślnie i bezpiecznie usunięty.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool AccommodationUnitExists(int? id)
    {
        return _context.AccommodationUnits.Any(e => e.Id == id);
    }
}
