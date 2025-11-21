namespace BT.Models
{
    public class ArizaBildir
    {
        public int Id { get; set; }

        public string? ArizaTur { get; set; }
        public string? Cihaz { get; set; }
        public string? Aciklama { get; set; }
        public string? Oncelik { get; set; }

        // --- View'ün beklediği alanlar ---
        public string? Durum { get; set; } = "Beklemede";
        public string? KullaniciAdi { get; set; }
        public DateTime? TalepTarihi { get; set; }   // null olabilir
        public string? Log { get; set; }
        public string? CozumYolu { get; set; }

    }
}
