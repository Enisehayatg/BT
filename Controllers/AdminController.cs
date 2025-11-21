using BT.Data;
using BT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BT.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // ==============================
        // DASHBOARD
        // ==============================
        public IActionResult Index()
        {
            ViewBag.BekleyenDonanim = _context.DonanimTalepleri.Count(x => x.Durum == "Beklemede");
            ViewBag.ToplamDonanim = _context.DonanimTalepleri.Count();
            ViewBag.BekleyenBakim = _context.BakimTalepleri.Count(x => x.Durum == "Beklemede");
            ViewBag.TamamlananBakim = _context.BakimTalepleri.Count(x => x.Durum == "Tamamlandı");

            ViewBag.YaklasanBakimlar = _context.BakimTalepleri
                .Where(x => x.PlanlananTarih >= DateTime.Today && x.PlanlananTarih <= DateTime.Today.AddDays(3))
                .ToList();

            ViewBag.YaklasanDonanimlar = _context.DonanimTalepleri
                .Where(x => x.PlanlananTarih != null && x.PlanlananTarih >= DateTime.Today && x.PlanlananTarih <= DateTime.Today.AddDays(3))
                .ToList();

            return View();
        }

        // ==============================
        // DONANIM TALEPLERİ
        // ==============================
        public IActionResult DonanimTalepleri(string filtre = "Beklemede")
        {
            var talepler = _context.DonanimTalepleri
                .Where(x => x.Durum == filtre)
                .ToList();

            ViewBag.Filtre = filtre;
            return View(talepler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Onayla(int id)
        {
            var talep = _context.DonanimTalepleri.Find(id);
            if (talep != null && talep.Durum == "Beklemede")
            {
                talep.Durum = "Onaylandı";
                talep.OnaylayanKisi = User.Identity?.Name ?? "admin";
                talep.OnayZamani = DateTime.Now;
                talep.Log = (talep.Log ?? "") + $"Onay: {talep.OnaylayanKisi} - {talep.OnayZamani:dd.MM.yyyy HH:mm}\n";
                _context.SaveChanges();
            }
            return RedirectToAction("DonanimTalepleri");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reddet(int id)
        {
            var talep = _context.DonanimTalepleri.Find(id);
            if (talep != null && talep.Durum == "Beklemede")
            {
                talep.Durum = "Reddedildi";
                talep.ReddedenKisi = User.Identity?.Name ?? "admin";
                talep.ReddetmeZamani = DateTime.Now;
                talep.Log = (talep.Log ?? "") + $"Red: {talep.ReddedenKisi} - {talep.ReddetmeZamani:dd.MM.yyyy HH:mm}\n";
                _context.SaveChanges();
            }
            return RedirectToAction("DonanimTalepleri");
        }

        // ==============================
        // BAKIM TALEPLERİ
        // ==============================
        public IActionResult BakimTalepleri(string filtre = "Beklemede")
        {
            var talepler = _context.BakimTalepleri
                .Where(x => x.Durum == filtre)
                .ToList();

            ViewBag.Filtre = filtre;
            return View(talepler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Tamamla(int id)
        {
            var talep = _context.BakimTalepleri.Find(id);
            if (talep != null && talep.Durum == "Beklemede")
            {
                talep.Durum = "Tamamlandı";
                talep.TamamlayanKisi = User.Identity?.Name ?? "admin";
                talep.TamamlanmaZamani = DateTime.Now;
                talep.Log = (talep.Log ?? "") + $"Tamamlandı: {talep.TamamlayanKisi} - {talep.TamamlanmaZamani:dd.MM.yyyy HH:mm}\n";
                _context.SaveChanges();
            }
            return RedirectToAction("BakimTalepleri");
        }

        // ==============================
        // TAKVİM
        // ==============================
        public IActionResult Takvim()
        {
            ViewBag.Bakimlar = _context.BakimTalepleri.ToList();
            ViewBag.Donanimlar = _context.DonanimTalepleri.ToList();
            return View();
        }

        // ==============================
        // ARIZA TAKİP
        // ==============================
        public IActionResult TaleplerTakip(string? q, string? tur, string? oncelik, string? durum)
        {
            var list = _context.ArizaBildir.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                list = list.Where(x =>
                    (x.Cihaz ?? "").Contains(q) ||
                    (x.Aciklama ?? "").Contains(q) ||
                    (x.KullaniciAdi ?? "").Contains(q));
            }

            if (!string.IsNullOrWhiteSpace(tur))
                list = list.Where(x => x.ArizaTur == tur);

            if (!string.IsNullOrWhiteSpace(oncelik))
                list = list.Where(x => x.Oncelik == oncelik);

            if (!string.IsNullOrWhiteSpace(durum))
                list = list.Where(x => x.Durum == durum);

            var model = list
                .OrderByDescending(x => x.TalepTarihi ?? DateTime.MinValue)
                .ThenByDescending(x => x.Id)
                .ToList();

            ViewBag.Toplam = _context.ArizaBildir.Count();
            ViewBag.Beklemede = _context.ArizaBildir.Count(x => x.Durum == "Beklemede");
            ViewBag.Cozuldu = _context.ArizaBildir.Count(x => x.Durum == "Çözüldü");
            ViewBag.Reddedildi = _context.ArizaBildir.Count(x => x.Durum == "Reddedildi");

            ViewBag.Q = q;
            ViewBag.Tur = tur;
            ViewBag.Oncelik = oncelik;
            ViewBag.Durum = durum;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ArizaCoz(int id, string cozumYolu)
        {
            var rec = _context.ArizaBildir.Find(id);
            if (rec != null)
            {
                rec.Durum = "Çözüldü";
                rec.CozumYolu = cozumYolu;
                var u = User.Identity?.Name ?? "admin";
                rec.Log = (rec.Log ?? "") + $"Çözüldü: {u} - {DateTime.Now:dd.MM.yyyy HH:mm}\n";
                _context.SaveChanges();
                TempData["Success"] = "Kayıt çözüldü ve çözüm yolu eklendi.";
            }
            return RedirectToAction(nameof(TaleplerTakip));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ArizaReddet(int id)
        {
            var rec = _context.ArizaBildir.Find(id);
            if (rec != null)
            {
                rec.Durum = "Reddedildi";
                var u = User.Identity?.Name ?? "admin";
                rec.Log = (rec.Log ?? "") + $"Reddedildi: {u} - {DateTime.Now:dd.MM.yyyy HH:mm}\n";
                _context.SaveChanges();
                TempData["Info"] = "Kayıt reddedildi.";
            }
            return RedirectToAction(nameof(TaleplerTakip));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ArizaBeklet(int id)
        {
            var rec = _context.ArizaBildir.Find(id);
            if (rec != null)
            {
                rec.Durum = "Beklemede";
                var u = User.Identity?.Name ?? "admin";
                rec.Log = (rec.Log ?? "") + $"Beklemeye alındı: {u} - {DateTime.Now:dd.MM.yyyy HH:mm}\n";
                _context.SaveChanges();
                TempData["Info"] = "Kayıt beklemeye alındı.";
            }
            return RedirectToAction(nameof(TaleplerTakip));
        }

        // ==============================
        // KULLANICI YÖNETİMİ
        // ==============================
        public IActionResult KullaniciYonetimi()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciEkle(User u)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(KullaniciYonetimi));

            _context.Users.Add(u);
            _context.SaveChanges();
            TempData["Success"] = "Kullanıcı eklendi.";
            return RedirectToAction(nameof(KullaniciYonetimi));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciSil(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = "Kullanıcı silindi.";
            }
            return RedirectToAction(nameof(KullaniciYonetimi));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciGuncelle(int id, string sifre)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(sifre))
                user.Sifre = sifre;

            _context.SaveChanges();
            TempData["Success"] = "Parola güncellendi.";
            return RedirectToAction(nameof(KullaniciYonetimi));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciRolDegistir(int id, string yeniRol)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            user.Rol = yeniRol;
            _context.SaveChanges();
            TempData["Success"] = "Rol güncellendi.";
            return RedirectToAction(nameof(KullaniciYonetimi));
        }

        // ==============================
        // RAPORLAR SAYFASI
        // ==============================
        public IActionResult Raporlar()
        {
            var cozumSuresiSaat = _context.ArizaBildir
                .Where(x => x.TamamlanmaTarihi != null && x.TalepTarihi != null)
                .Select(x => EF.Functions.DateDiffMinute(x.TalepTarihi.Value, x.TamamlanmaTarihi.Value))
                .ToList();

            ViewBag.ToplamCozulen = _context.ArizaBildir.Count(x => x.Durum == "Çözüldü");
            ViewBag.OrtalamaSure = cozumSuresiSaat.Count > 0 ? (cozumSuresiSaat.Average() / 60).ToString("0.0") : "0";
            ViewBag.EnHizliDakika = cozumSuresiSaat.Count > 0 ? cozumSuresiSaat.Min() : 0;
            ViewBag.EnGecDakika = cozumSuresiSaat.Count > 0 ? cozumSuresiSaat.Max() : 0;

            var son7gun = DateTime.Today.AddDays(-6);
            var gunluk = _context.ArizaBildir
                .Where(x => x.TamamlanmaTarihi >= son7gun && x.Durum == "Çözüldü")
                .AsEnumerable()
                .GroupBy(x => x.TamamlanmaTarihi!.Value.Date)
                .OrderBy(x => x.Key)
                .ToDictionary(x => x.Key.ToString("dd.MM"), x => x.Count());

            ViewBag.Gunler = gunluk.Keys.ToList();
            ViewBag.GunlukCozulenSayisi = gunluk.Values.ToList();

            return View();
        }


    }
}
