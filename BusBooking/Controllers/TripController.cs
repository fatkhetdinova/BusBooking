using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BusBooking.Data;
using BusBooking.Models;
using System.Security.Claims;

namespace BusBooking.Controllers
{
    public class TripController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TripController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Search(string fromCity, string toCity, DateTime? date)
        {
            var query = _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .Include(t => t.TripSeats)
                .AsQueryable();

            if (!string.IsNullOrEmpty(fromCity))
                query = query.Where(t => t.Route.DepartureCity.ToLower() == fromCity.ToLower());

            if (!string.IsNullOrEmpty(toCity))
                query = query.Where(t => t.Route.ArrivalCity.ToLower() == toCity.ToLower());

            var trips = await query.ToListAsync();
            return View("SearchResults", trips);
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> SelectSeat(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Bus)
                .Include(t => t.Route)
                .Include(t => t.TripSeats)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null)
                return NotFound();

            if (!trip.TripSeats.Any())
            {
                for (int i = 1; i <= trip.Bus.TotalSeats; i++)
                {
                    trip.TripSeats.Add(new TripSeat
                    {
                        TripId = trip.Id,
                        SeatNumber = i,
                        IsAvailable = true,
                        IsComfortClass = (i % 6 == 0)
                    });
                }
                await _context.SaveChangesAsync();
            }

            return View(trip);
        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateBooking(int tripId, int seatNumber, BookingViewModel model)
        {
            Console.WriteLine($"=== CreateBooking вызван ===");
            Console.WriteLine($"tripId: {tripId}, seatNumber: {seatNumber}");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Console.WriteLine($"UserId: {userId}");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Пользователь не авторизован";
                return RedirectToAction("Login", "Account");
            }
            var trip = await _context.Trips.FindAsync(tripId);
            if (trip != null)
            {
                trip.AvailableSeats = trip.TripSeats.Count(s => s.IsAvailable);
                await _context.SaveChangesAsync();
            }

            var tripSeat = await _context.TripSeats
                .FirstOrDefaultAsync(ts => ts.TripId == tripId && ts.SeatNumber == seatNumber);

            if (tripSeat == null || !tripSeat.IsAvailable)
            {
                TempData["Error"] = "Это место уже занято!";
                return RedirectToAction("SelectSeat", new { id = tripId });
            }

            var booking = new Booking
            {
                UserId = userId,
                TripId = tripId,
                TripSeatId = tripSeat.Id,
                BookingDate = DateTime.Now,
                Status = "New",
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                IndividualRequests = model.IndividualRequests,
                HasChildSeat = model.HasChildSeat,
                HasAnimal = model.HasAnimal,
                HasBigLuggage = model.HasBigLuggage,
                NeedIntermediateStop = model.NeedIntermediateStop,
                IsComfortClass = model.IsComfortClass,
                StopRequest = model.StopRequest
            };

            if (model.IsComfortClass && !tripSeat.IsComfortClass)
            {
                TempData["Error"] = "Выбранное место не относится к комфорт-классу!";
                return RedirectToAction("SelectSeat", new { id = tripId });
            }

            tripSeat.IsAvailable = false;
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Бронирование успешно создано!";
            return RedirectToAction("MyBookings", "Booking");

        }
    }
}