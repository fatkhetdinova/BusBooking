using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BusBooking.Data;
using BusBooking.Models;

namespace BusBooking.Controllers
{
    [Authorize(Roles = "Dispatcher")]
    public class DispatcherController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DispatcherController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var stats = new
            {
                TotalBookings = await _context.Bookings.CountAsync(),
                NewBookings = await _context.Bookings.CountAsync(b => b.Status == "New"),
                ConfirmedBookings = await _context.Bookings.CountAsync(b => b.Status == "Confirmed"),
                CancelledBookings = await _context.Bookings.CountAsync(b => b.Status == "Cancelled")
            };

            ViewBag.Stats = stats;
            return View();
        }


        public async Task<IActionResult> Bookings(string status = null)
        {
            var query = _context.Bookings
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Route)
                .Include(b => b.TripSeat)
                .OrderByDescending(b => b.BookingDate)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                query = query.Where(b => b.Status == status);
            }

            var bookings = await query.ToListAsync();
            ViewBag.CurrentStatus = status;
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null && booking.Status == "New")
            {
                booking.Status = "Confirmed";
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Бронирование #{id} подтверждено";
            }
            return RedirectToAction("Bookings");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.TripSeat)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking != null && booking.Status != "Cancelled")
            {
                booking.Status = "Cancelled";
                if (booking.TripSeat != null)
                {
                    booking.TripSeat.IsAvailable = true;
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Бронирование #{id} отменено";
            }
            return RedirectToAction("Bookings");
        }


        public async Task<IActionResult> Routes()
        {
            var routes = await _context.Routes.OrderBy(r => r.DepartureCity).ToListAsync();
            return View(routes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRoute(TransportRoute route)
        {
            Console.WriteLine($"=== AddRoute вызван ===");
            Console.WriteLine($"Name: {route.Name}, Price: {route.BasePrice}");

            if (ModelState.IsValid)
            {
                _context.Routes.Add(route);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Маршрут добавлен";
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Ошибка валидации: {error.ErrorMessage}");
                }
                TempData["Error"] = "Ошибка при добавлении";
            }
            return RedirectToAction("Routes");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRoute(int id)
        {
            var route = await _context.Routes.FindAsync(id);
            if (route != null)
            {
                var hasTrips = await _context.Trips.AnyAsync(t => t.RouteId == id);
                if (hasTrips)
                {
                    TempData["Error"] = "Нельзя удалить маршрут, на котором есть рейсы";
                }
                else
                {
                    _context.Routes.Remove(route);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Маршрут '{route.Name}' удалён";
                }
            }
            return RedirectToAction("Routes");
        }


        public async Task<IActionResult> Trips()
        {
            var trips = await _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .OrderByDescending(t => t.DepartureTime)
                .ToListAsync();

            ViewBag.Routes = await _context.Routes.ToListAsync();
            ViewBag.Buses = await _context.Buses.ToListAsync();
            return View(trips);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTrip(Trip trip)
        {
            if (trip == null)
            {
                TempData["Error"] = "Ошибка: данные не переданы";
                return RedirectToAction("Trips");
            }

            var routeExists = await _context.Routes.AnyAsync(r => r.Id == trip.RouteId);
            if (!routeExists)
            {
                TempData["Error"] = $"Маршрут с ID {trip.RouteId} не найден";
                return RedirectToAction("Trips");
            }

            var bus = await _context.Buses.FindAsync(trip.BusId);
            if (bus != null)
            {
                trip.AvailableSeats = bus.TotalSeats;
            }
            else
            {
                TempData["Error"] = "Автобус не найден";
                return RedirectToAction("Trips");
            }

            trip.IsCharter = false;

            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Рейс успешно добавлен";
            return RedirectToAction("Trips");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTrip(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.TripSeats)
                .Include(t => t.Bookings)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip != null)
            {
                if (trip.Bookings.Any())
                {
                    TempData["Error"] = "Нельзя удалить рейс, на который есть бронирования";
                }
                else
                {
                    _context.TripSeats.RemoveRange(trip.TripSeats);
                    _context.Trips.Remove(trip);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Рейс #{id} удалён";
                }
            }
            return RedirectToAction("Trips");
        }

        public async Task<IActionResult> Buses()
        {
            var buses = await _context.Buses.OrderBy(b => b.Model).ToListAsync();
            return View(buses);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBus(Bus bus)
        {
            if (bus == null)
            {
                TempData["Error"] = "Ошибка: данные не переданы";
                return RedirectToAction("Buses");
            }


            if (string.IsNullOrEmpty(bus.Model) || string.IsNullOrEmpty(bus.RegistrationNumber) || bus.TotalSeats <= 0)
            {
                TempData["Error"] = "Заполните все поля (модель, госномер, количество мест)";
                return RedirectToAction("Buses");
            }

            _context.Buses.Add(bus);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Автобус '{bus.Model}' добавлен";

            return RedirectToAction("Buses");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBus(int id)
        {
            var bus = await _context.Buses.FindAsync(id);
            if (bus == null)
            {
                TempData["Error"] = "Автобус не найден";
                return RedirectToAction("Buses");
            }

            var hasTrips = await _context.Trips.AnyAsync(t => t.BusId == id);
            if (hasTrips)
            {
                TempData["Error"] = "Нельзя удалить автобус, у которого есть рейсы";
                return RedirectToAction("Buses");
            }

            _context.Buses.Remove(bus);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Автобус '{bus.Model}' удалён";

            return RedirectToAction("Buses");
        }

        public async Task<IActionResult> CharterRequests(string status = null)
        {
            var query = _context.CharterRequests
                .Include(r => r.AssignedBus)
                .OrderByDescending(r => r.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                query = query.Where(r => r.Status == status);
            }

            var requests = await query.ToListAsync();
            ViewBag.CurrentStatus = status;
            ViewBag.Buses = await _context.Buses.ToListAsync(); 

           
            System.Diagnostics.Debug.WriteLine($"Найдено автобусов: {ViewBag.Buses.Count}");

            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmCharter(int id, int busId, decimal hourlyPrice, string? comment)
        {
            var request = await _context.CharterRequests
                .FirstOrDefaultAsync(r => r.Id == id);

            var bus = await _context.Buses.FindAsync(busId);

            if (request != null && bus != null)
            {
                request.Status = "Confirmed";
                request.AssignedBusId = busId;
                request.DispatcherComment = comment;
                request.Price = hourlyPrice * request.HoursCount;

                await _context.SaveChangesAsync();
                TempData["Success"] = $"✅ Заявка #{id} подтверждена. Назначен {bus.Model}. Стоимость: {request.Price} ₽";
            }
            else
            {
                TempData["Error"] = "❌ Не удалось подтвердить заявку. Проверьте наличие автобуса.";
            }

            return RedirectToAction("CharterRequests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectCharter(int id, string? comment)
        {
            var request = await _context.CharterRequests.FindAsync(id);

            if (request != null)
            {
                request.Status = "Rejected";
                request.DispatcherComment = comment;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Заявка #{id} отклонена";
            }

            return RedirectToAction("CharterRequests");
        }

     
        [HttpGet]
        public async Task<IActionResult> QuickConfirmCharter(int id, int busId)
        {
            var request = await _context.CharterRequests.FindAsync(id);
            var bus = await _context.Buses.FindAsync(busId);

            if (request != null && request.Status == "New" && bus != null)
            {
                request.Status = "Confirmed";
                request.AssignedBusId = busId;
                request.AssignedBus = bus; 

                await _context.SaveChangesAsync();
                TempData["Success"] = $"✅ Заявка #{id} подтверждена. Назначен {bus.Model} ({bus.RegistrationNumber})";
            }
            else
            {
                TempData["Error"] = "❌ Не удалось подтвердить заявку";
            }

            return RedirectToAction("CharterRequests");
        }

        [HttpGet]
        public async Task<IActionResult> QuickRejectCharter(int id)
        {
            var request = await _context.CharterRequests.FindAsync(id);

            if (request != null && request.Status == "New")
            {
                request.Status = "Rejected";
                await _context.SaveChangesAsync();
                TempData["Success"] = $"❌ Заявка #{id} отклонена";
            }
            else
            {
                TempData["Error"] = "❌ Не удалось отклонить заявку";
            }

            return RedirectToAction("CharterRequests");
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmBookingLink(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null && booking.Status == "New")
            {
                booking.Status = "Confirmed";
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Бронирование #{id} подтверждено";
            }
            else
            {
                TempData["Error"] = "Не удалось подтвердить";
            }
            return RedirectToAction("Bookings");
        }


        [HttpGet]
        public async Task<IActionResult> CancelBookingLink(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.TripSeat)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking != null && booking.Status != "Cancelled")
            {
                booking.Status = "Cancelled";
                if (booking.TripSeat != null)
                {
                    booking.TripSeat.IsAvailable = true;
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Бронирование #{id} отменено";
            }
            else
            {
                TempData["Error"] = "Не удалось отменить";
            }
            return RedirectToAction("Bookings");
        }

    }

}