using Microsoft.AspNetCore.Mvc;
using Lab3.Models;

namespace Lab3.Controllers
{
    public class WorkshopsController : Controller
    {
        // Static list to act database
        private static List<Rsvp> _reservations = new List<Rsvp>();

        // GET: /Workshops/Index
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Workshops/RsvpForm
        [HttpGet]
        public IActionResult RsvpForm()
        {
            return View();
        }

        // POST: /Workshops/Confirm
        [HttpPost]
        public IActionResult Confirm(Rsvp model)
        {
            // 1. Add to in-memory list
            _reservations.Add(model);

            // 2. Set confirmation message
            ViewData["Message"] = $"Thanks for registering, {model.FullName}!";

            // 3. Return the strongly typed view
            return View(model);
        }

        // GET: /Workshops/Registrations
        public IActionResult Registrations()
        {
            // Pass the list to the view
            return View(_reservations);
        }
    }
}
