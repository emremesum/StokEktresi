using Microsoft.EntityFrameworkCore;


namespace _12MStokEktresi.DataAccess.EntityModels
{
    [Keyless]   // *** KRİTİK ***
    public class StokEktresiRow
    {
        public long SiraNo { get; set; }
        public string? IslemTur { get; set; }
        public string? EvrakNo { get; set; }
        public string? Tarih { get; set; }
        public decimal GirisMiktar { get; set; }
        public decimal CikisMiktar { get; set; }
        public decimal Stok { get; set; }
    }
}

