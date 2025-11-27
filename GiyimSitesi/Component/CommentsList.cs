using GiyimSitesi.Data;
using Microsoft.AspNetCore.Mvc;

namespace GiyimSitesi.Component
{
    public class CommentsList : ViewComponent 
    {
        private readonly GiyimDbContext _context;
        public CommentsList(GiyimDbContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke(int urunId)
        {
            var comments = _context.Commentss
                .Where(c => c.UrunId == urunId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
            return View(comments);
        }
    }

}
  

