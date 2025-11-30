namespace _12MStokEktresi.DataAccess.EntityModels
{
    public class StokEktresiViewModel
    {
    
        public string? MalKodu { get; set; } = string.Empty;
        public DateTime? BaslangicTarihi { get; set; } = DateTime.Today.AddMonths(-1);
        public DateTime? BitisTarihi { get; set; } = DateTime.Today;
        public List<StokEktresiRow>? Sonuclar { get; set; }
    }
}
