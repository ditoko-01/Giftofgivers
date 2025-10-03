using Microsoft.AspNetCore.Mvc;
using GiftofTheGiversApp.Data;
using GiftofTheGiversApp.Models;

namespace GiftOfTheGiversApp.Controllers
{
    public class IncidentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IncidentController(ApplicationDbContext context) => _context = context;

        public IActionResult Index() => View(_context.Incidents.ToList());

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Incident incident)
        {
            if (ModelState.IsValid)
            {
                _context.Incidents.Add(incident);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(incident);
        }
    }
}
