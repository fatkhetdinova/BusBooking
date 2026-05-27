using Microsoft.AspNetCore.Mvc;

namespace BusBooking.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult About()
        {
            ViewData["Title"] = "О компании";
            return View();
        }

        public IActionResult Reviews()
        {
            ViewData["Title"] = "Отзывы";
            return View();
        }
        public IActionResult Contacts()
        {
            ViewData["Title"] = "Контакты";
            return View();
        }

   
        public IActionResult Services()
        {
            ViewData["Title"] = "Услуги";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}