using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BusBooking.Data;
using BusBooking.Models;
using System.Security.Claims;

namespace BusBooking.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var bookings = await _context.Bookings
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Route)
                .Include(b => b.TripSeat)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var booking = await _context.Bookings
                .Include(b => b.TripSeat)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (booking != null && booking.Status != "Cancelled")
            {
                booking.Status = "Cancelled";
                if (booking.TripSeat != null)
                {
                    booking.TripSeat.IsAvailable = true;
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = "Бронирование отменено";
            }

            return RedirectToAction("MyBookings");
        }
    }
}