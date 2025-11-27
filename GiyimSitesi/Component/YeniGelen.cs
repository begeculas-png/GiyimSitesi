using GiyimSitesi.Data;
using Microsoft.AspNetCore.Mvc;

namespace GiyimSitesi.Component
{
    public class YeniGelen : ViewComponent
    {
        private readonly GiyimDbContext _context;
        public YeniGelen(GiyimDbContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke() 
        {
            var yenigelenlist = _context.Urunlers.Take(8).OrderByDescending(x => x.UrunId).ToList();
            return View(yenigelenlist);
        }
    }
}
