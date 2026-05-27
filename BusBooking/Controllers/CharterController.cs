using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BusBooking.Data;
using BusBooking.Models;
using System.Security.Claims;

namespace BusBooking.Controllers
{
    [Authorize]
    public class CharterController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CharterController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Request()
        {
            var model = new CharterRequest
            {
                TripDate = DateTime.Now.AddDays(7),
                HoursCount = 4,
                PassengerCount = 1,
                FullName = User.Identity.Name ?? "",
                Email = User.FindFirstValue(ClaimTypes.Email) ?? ""
            };
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Request(CharterRequest model)
        {
 
            System.Diagnostics.Debug.WriteLine("=== НАЧАЛО ОБРАБОТКИ ЗАЯВКИ ===");
            System.Diagnostics.Debug.WriteLine($"DepartureCity: '{model.DepartureCity}'");
            System.Diagnostics.Debug.WriteLine($"ArrivalCity: '{model.ArrivalCity}'");
            System.Diagnostics.Debug.WriteLine($"TripDate: '{model.TripDate}'");
            System.Diagnostics.Debug.WriteLine($"HoursCount: {model.HoursCount}");
            System.Diagnostics.Debug.WriteLine($"PassengerCount: {model.PassengerCount}");
            System.Diagnostics.Debug.WriteLine($"VehicleType: '{model.VehicleType}'");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

   
            if (model.TripDate == default(DateTime) || model.TripDate < new DateTime(2025, 1, 1))
            {
                model.TripDate = DateTime.Now.AddDays(7);
                System.Diagnostics.Debug.WriteLine($"Дата заменена на: {model.TripDate}");
            }

            model.UserId = userId;
            model.Status = "New";
            model.CreatedAt = DateTime.Now;

            _context.CharterRequests.Add(model);
            await _context.SaveChangesAsync();

            System.Diagnostics.Debug.WriteLine($"ЗАЯВКА СОЗДАНА! ID: {model.Id}");
            System.Diagnostics.Debug.WriteLine($"Сохраненная дата: {model.TripDate}");

            TempData["Success"] = "Заявка на аренду отправлена!";
            return RedirectToAction("MyRequests");
        }

        [HttpGet]
        public async Task<IActionResult> MyRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var requests = await _context.CharterRequests
                .Include(r => r.AssignedBus) 
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var request = await _context.CharterRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (request != null && request.Status == "New")
            {
                request.Status = "Cancelled";
                await _context.SaveChangesAsync();
                TempData["Success"] = "Заявка отменена";
            }
            else
            {
                TempData["Error"] = "Не удалось отменить заявку";
            }

            return RedirectToAction("MyRequests");
        }
   
    }
}