using System.Diagnostics;
using GiyimSitesi.Data;
using GiyimSitesi.Models;
using Microsoft.AspNetCore.Mvc;

namespace GiyimSitesi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly GiyimDbContext _context;
        public HomeController(ILogger<HomeController> logger, GiyimDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult UrunDetay(int id)
        {
            var urun = _context.Urunlers.FirstOrDefault(u => u.UrunId == id);

            if (urun == null)
                return NotFound();

            return View(urun);  
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
       
    }
}
