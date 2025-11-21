using System.ComponentModel.DataAnnotations;

namespace BT.Models
{
    public class BakimTalep
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ekipman zorunludur.")]
        [Display(Name = "Ekipman")]
        public string Ekipman { get; set; }

        [Required(ErrorMessage = "Planlanan tarih zorunludur.")]
        [Display(Name = "Planlanan Tarih")]
        [DataType(DataType.Date)]
        public DateTime PlanlananTarih { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; }

        public string Durum { get; set; }
        public string KullaniciAdi { get; set; }
        public DateTime TalepTarihi { get; set; }
        public string? TamamlayanKisi { get; set; }
        public DateTime? TamamlanmaZamani { get; set; }
        public string? Log { get; set; } // JSON veya metin olarak işlem geçmişi
    }
}




