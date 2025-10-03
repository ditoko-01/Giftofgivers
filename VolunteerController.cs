using Microsoft.AspNetCore.Mvc;
using GiftofTheGiversApp.Data;
using GiftofTheGiversApp.Models;

namespace GiftofTheGiversApp.Controllers
{
    public class VolunteerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VolunteerController(ApplicationDbContext context) => _context = context;

        public IActionResult Index() => View(_context.Volunteers.ToList());

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(Volunteer volunteer)
        {
            if (ModelState.IsValid)
            {
                _context.Volunteers.Add(volunteer);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(volunteer);
        }
    }
}
