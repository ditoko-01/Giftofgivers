using Microsoft.AspNetCore.Mvc;
using GiftofTheGiversApp.Data;
using GiftofTheGiversApp.Models;

namespace GiftofTheGiversApp.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonationController(ApplicationDbContext context) => _context = context;

        public IActionResult Index() => View(_context.Donations.ToList());

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Donation donation)
        {
            if (ModelState.IsValid)
            {
                _context.Donations.Add(donation);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(donation);
        }
    }
}
