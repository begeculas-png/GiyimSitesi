using GiyimSitesi.Data;
using GiyimSitesi.Models;
using Microsoft.AspNetCore.Mvc;

namespace GiyimSitesi.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly GiyimDbContext _context;//global tanımlanan _context bu sayfa her yerden çağırabileyim private seçildi değiştirilmesin diye
        public KullaniciController(GiyimDbContext context) 
        {
            _context = context;
        }//otomatik Constructor oluşturuldu    
        public IActionResult Index()
        {
            var result = _context.Kullanicilars.ToList();//veritabanındaki kullanıcıları getirir
            return View(result);
        }
        [HttpGet]
        public IActionResult Edit(int id) 
        {
            var bul = _context.Kullanicilars.Find(id);
            return View(bul);
        }
        [HttpGet]
        public IActionResult Delete(int id) 
        {
            var bul = _context.Kullanicilars.Find(id);
            if (bul == null)
            {
                return NotFound();
            }
            _context.Kullanicilars.Remove(bul);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Kullanicilar formlagelen) 
        {
            if (!ModelState.IsValid) 
            {
                return View();
            }
            else 
            {
                formlagelen.KayıtTarihi = DateTime.Now;
                _context.Kullanicilars.Add(formlagelen);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public IActionResult Edit(Kullanicilar formlagelen) 
        {
            var bul = _context.Kullanicilars.Find(formlagelen.KullaniciID);
            if (bul == null)
            {
                return NotFound();
            }
            bul.Ad = formlagelen.Ad;
            bul.Soyad = formlagelen.Soyad;
            bul.Eposta = formlagelen.Eposta;
            bul.SifreHash = formlagelen.SifreHash;
            bul.Telefon = formlagelen.Telefon;
            bul.Rol = formlagelen.Rol;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
