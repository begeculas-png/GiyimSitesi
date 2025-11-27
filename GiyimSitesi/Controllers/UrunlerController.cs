using GiyimSitesi.Data;
using GiyimSitesi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GiyimSitesi.Controllers
{
    public class UrunlerController : Controller
    {
        private readonly GiyimDbContext _context;

        public UrunlerController(GiyimDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var result = _context.Urunlers.ToList();
            return View(result);
        }
        [HttpGet]
        public IActionResult Detay(int id) 
        {
            var urun = _context.Urunlers.FirstOrDefault(u => u.UrunId == id);
            if (urun == null) 
            {
                return NotFound();
            }
            return View(urun);
        }
        [HttpGet]
        public IActionResult Edit(int id) 
        {
            var urun = _context.Urunlers.FirstOrDefault(u => u.UrunId == id );
            ViewBag.Kategoriler = new SelectList(_context.Kategorilers, "KategoriId", "KategoriAd");

            if (urun == null)
            {
                return NotFound();
            }
            return View(urun);
        }
        [HttpPost]
        public IActionResult Delete(Urunler urunler) 
        {
            if (urunler.UrunId == null) 
            {
                return NotFound();
            }
            var urun = _context.Urunlers.FirstOrDefault(u => u.UrunId == urunler.UrunId);
            if (urun == null) 
            {
                return NotFound();
            }
            _context.Urunlers.Remove(urun);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Create() 
        {
            ViewBag.Kategoriler = new SelectList(_context.Kategorilers, "KategoriId", "KategoriAd");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Urunler urun, IFormFile Picture) 
        {
            if (Picture != null && Picture.Length > 0) 
            {
                var uzanti = Path.GetExtension(Picture.FileName).ToLower();//dosya uzantısını al
                if (uzanti != ".jpg" && uzanti != ".png" && uzanti != ".jpeg") 
                {
                    ModelState.AddModelError("Picture", "Sadece .jpg, .png ve .jpeg uzantılı dosyalar yüklenebilir.");
                    ViewBag.Kategoriler = new SelectList(_context.Kategorilers, "KategoriId", "KategoriAd");
                    return View(urun);//tekrar view create e dön
                }
                var yenidosya = Guid.NewGuid().ToString() + uzanti; //dosya adını benzersiz yapmak için guid kullanıldı 
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Product_Image/", yenidosya);// dosyayı kaydet kullanılacak yolu belirle
                using (var stream = new FileStream(filePath, FileMode.Create)) 
                {
                    Picture.CopyTo(stream);
                }
                urun.GorselUrl = "/Product_Image/" + yenidosya;
            }
            if (ModelState.IsValid) 
            {
                _context.Urunlers.Add(urun);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Kategoriler = new SelectList(_context.Kategorilers, "KategoriId", "KategoriAd");
            return View(urun);
        }
        [HttpPost]
        public IActionResult Edit(Urunler urun, IFormFile Picture) 
        {
            if (Picture != null && Picture.Length > 0)
            {
                var uzanti = Path.GetExtension(Picture.FileName).ToLower();//dosya uzantısını al
                if (uzanti != ".jpg" && uzanti != ".png" && uzanti != ".jpeg")
                {
                    ModelState.AddModelError("Picture", "Sadece .jpg, .png ve .jpeg uzantılı dosyalar yüklenebilir.");
                    ViewBag.Kategoriler = new SelectList(_context.Kategorilers, "KategoriId", "KategoriAd");
                    return View(urun);//tekrar view create e dön
                }
                var yenidosya = Guid.NewGuid().ToString() + uzanti; //dosya adını benzersiz yapmak için guid kullanıldı 
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Product_Image/", yenidosya);// dosyayı kaydet kullanılacak yolu belirle
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    Picture.CopyTo(stream);
                }
                urun.GorselUrl = "/Product_Image/" + yenidosya;
            }
            if (ModelState.IsValid) 
            {
                _context.Urunlers.Update(urun);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Kategoriler = new SelectList(_context.Kategorilers, "KategoriId", "KategoriAd");
            return View(urun);
        }
        
    }
}
