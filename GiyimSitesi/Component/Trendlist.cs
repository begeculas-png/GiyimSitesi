using GiyimSitesi.Data;
using Microsoft.AspNetCore.Mvc;

namespace GiyimSitesi.Component
{
    public class Trendlist : ViewComponent
    {
        private readonly GiyimDbContext _context;
        public Trendlist(GiyimDbContext context) 
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var trendlist = _context.Urunlers.ToList();
            return View(trendlist);
        }
    }
}
