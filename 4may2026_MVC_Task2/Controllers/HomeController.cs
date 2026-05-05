using _4may2026_MVC_Task2.DAL;
using _4may2026_MVC_Task2.Models;
using Microsoft.AspNetCore.Mvc;

namespace _4may2026_MVC_Task2.Controllers
{
    public class HomeController : Controller
    {
        private FitnessDbContext _context { get; }
        public HomeController(FitnessDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Trainer> trainers = _context.trainers.ToList();
            return View(trainers);
        }
    }
}
