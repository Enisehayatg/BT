using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BT.Models;
using BT.Data;
using System.Security.Claims;

namespace BT.Controllers
{
    [Authorize(Policy = "EmployeeOrAdmin")]
    public class PortalController : Controller
    {
        private readonly AppDbContext _context;
        public PortalController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult DonanimTalep()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DonanimTalep(DonanimTalep talep)
        {
            talep.KullaniciAdi = User.Identity.Name;
            talep.Durum = "Beklemede";
            //if (ModelState.IsValid)
            //{

            //    talep.TalepTarihi = DateTime.Now;
            //    _context.DonanimTalepleri.Add(talep);
            //    _context.SaveChanges();
            //    ViewBag.Basarili = true;
            //}
            talep.TalepTarihi = DateTime.Now;
            _context.DonanimTalepleri.Add(talep);
            _context.SaveChanges();
            ViewBag.Basarili = true;
            return View();
        }

        [HttpGet]
        public IActionResult BakimTalep()
        {
            return View();
        }

        [HttpPost]
        public IActionResult BakimTalep(BakimTalep talep)
        {

            talep.KullaniciAdi = User.Identity.Name;
            talep.Durum = "Beklemede";
            talep.TalepTarihi = DateTime.Now;
            _context.BakimTalepleri.Add(talep);
            _context.SaveChanges();
            ViewBag.Basarili = true;
            return View();
        }



        public IActionResult Taleplerim()
        {
            var kullanici = User.Identity.Name;
            // Sadece mevcut kolonları çekiyoruz, d.Log gibi migration uyumsuzluğu olan alanlar kullanılmıyor
            var donanimTalepler = _context.DonanimTalepleri
                .Where(x => x.KullaniciAdi == kullanici)
                .Select(x => new DonanimTalep
                {
                    Id = x.Id,
                    CihazTuru = x.CihazTuru,
                    Model = x.Model,
                    Adet = x.Adet,
                    Gerekce = x.Gerekce,
                    Durum = x.Durum,
                    KullaniciAdi = x.KullaniciAdi,
                    TalepTarihi = x.TalepTarihi
                }).ToList();
            var bakimTalepler = _context.BakimTalepleri
                .Where(x => x.KullaniciAdi == kullanici)
                .Select(x => new BakimTalep
                {
                    Id = x.Id,
                    Ekipman = x.Ekipman,
                    PlanlananTarih = x.PlanlananTarih,
                    Aciklama = x.Aciklama,
                    Durum = x.Durum,
                    KullaniciAdi = x.KullaniciAdi,
                    TalepTarihi = x.TalepTarihi
                }).ToList();
            ViewBag.DonanimTalepler = donanimTalepler;
            ViewBag.BakimTalepler = bakimTalepler;
            return View();
        }

        [HttpGet]
        public IActionResult ArizaBildir()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ArizaBildir(ArizaBildir arizaBildir)
        {
            _context.ArizaBildir.Add(arizaBildir);
            _context.SaveChanges();

            // Burada arıza kaydı DB'ye eklenebilir, şimdilik ViewBag ile başarı mesajı
            ViewBag.Basarili = true;
            return View();
        }
    }
}


