using System.ComponentModel.DataAnnotations;

namespace BT.Models
{
    public class DonanimTalep
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Cihaz türü zorunludur.")]
        [Display(Name = "Cihaz Türü")]
        public string CihazTuru { get; set; }

        [Required(ErrorMessage = "Model zorunludur.")]
        [Display(Name = "Model")]
        public string Model { get; set; }

        [Required(ErrorMessage = "Adet zorunludur.")]
        [Range(1, 100, ErrorMessage = "Adet 1 ile 100 arasında olmalıdır.")]
        [Display(Name = "Adet")]
        public int Adet { get; set; }

        [Required(ErrorMessage = "Gerekçe zorunludur.")]
        [Display(Name = "Gerekçe")]
        public string Gerekce { get; set; }

        public string Durum { get; set; }
        public string KullaniciAdi { get; set; }
        public DateTime TalepTarihi { get; set; }
        public DateTime? PlanlananTarih { get; set; }
        public string? OnaylayanKisi { get; set; }
        public DateTime? OnayZamani { get; set; }
        public string? ReddedenKisi { get; set; }
        public DateTime? ReddetmeZamani { get; set; }
        public string? Log { get; set; } // JSON veya metin olarak işlem geçmişi
    }
}

