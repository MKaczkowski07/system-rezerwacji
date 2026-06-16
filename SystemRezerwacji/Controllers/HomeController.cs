using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Linq;
using SystemRezerwacji.Data;
using SystemRezerwacji.Models;

namespace SystemRezerwacji.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApplicationDbContext _context;


        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var activeUnits = await _context.AccommodationUnits
                .Where(u => u.IsActive)
                .ToListAsync();

            return View(activeUnits);
        }

        // GET: Home/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var accommodationUnit = await _context.AccommodationUnits
                .FirstOrDefaultAsync(m => m.Id == id);

            if (accommodationUnit == null)
            {
                return NotFound();
            }

            if (!accommodationUnit.IsActive)
            {
                return NotFound();
            }

            return View(accommodationUnit);
        }

        public IActionResult Location()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}