using Microsoft.AspNetCore.Mvc;
using BusBooking.Data;
using Microsoft.EntityFrameworkCore;

namespace BusBooking.Controllers
{
    public class FleetController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FleetController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var buses = await _context.Buses.ToListAsync();
            return View(buses);
        }

        public IActionResult BusDetails()
        {
            ViewData["Title"] = "Автобусы";
            return View();
        }

        public IActionResult MinibusDetails()
        {
            ViewData["Title"] = "Микроавтобусы";
            return View();
        }


        public IActionResult CarDetails()
        {
            ViewData["Title"] = "Легковые автомобили";
            return View();
        }
    }
}