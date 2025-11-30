using _12MStokEktresi.DataAccess;
using _12MStokEktresi.DataAccess.EntityModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _12M_StokEktresi.Pages
{
    public class IndexModel : PageModel
    {
        private readonly StokEktresiDbContext _context;

        [BindProperty]
        public StokEktresiViewModel Input { get; set; } = new();

        public IndexModel(StokEktresiDbContext context)
        {
            _context = context;
        }

        //  Sayfa ilk açıldığında tüm sonuçları getirildi (filtresiz)
        public async Task OnGetAsync()
        {
            Input.Sonuclar = await FiltresizStokGetirAsync();
        }

        //   Filtre uygulayarak sonuçları getirildi
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            int? bas = Input.BaslangicTarihi.HasValue
                ? Convert.ToInt32(Input.BaslangicTarihi.Value.ToOADate())
                : null;

            int? bit = Input.BitisTarihi.HasValue
                ? Convert.ToInt32(Input.BitisTarihi.Value.ToOADate())
                : null;

            bool parametreBos =
                string.IsNullOrWhiteSpace(Input.MalKodu) &&
                bas == null &&
                bit == null;

            Input.Sonuclar = parametreBos
                ? await FiltresizStokGetirAsync()  // tüm veriler
                : await FiltreliStokGetirAsync(Input.MalKodu, bas, bit);

            return Page();
        }

            
        private async Task<List<StokEktresiRow>> FiltresizStokGetirAsync()
        {
            
            return await _context.Sti
                .FromSqlRaw("EXEC sp_StokEkstresi @p0, @p1, @p2",
                            DBNull.Value, DBNull.Value, DBNull.Value)
                .ToListAsync();
        }

        private async Task<List<StokEktresiRow>> FiltreliStokGetirAsync(string? malKodu, int? bas, int? bit)
        {
            return await _context.Sti
                .FromSqlRaw("EXEC sp_StokEkstresi @p0, @p1, @p2",
                            (object?)malKodu ?? DBNull.Value,
                            (object?)bas ?? DBNull.Value,
                            (object?)bit ?? DBNull.Value)
                .ToListAsync();
        }
    }
}
