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

        public IndexModel(StokEktresiDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public StokEktresiViewModel Input { get; set; } = new();

        public void OnGet()
        {

        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();
            string malKodu = Input.MalKodu ?? string.Empty;
            int bas = Convert.ToInt32(Input.BaslangicTarihi.ToOADate());
            int bit = Convert.ToInt32(Input.BitisTarihi.ToOADate());

            var result = await _context.Sti
                .FromSqlRaw("EXEC dbo.sp_StokEkstresi @p0, @p1, @p2",
                            Input.MalKodu, bas, bit)
                .ToListAsync();

            Input.Sonuclar = result;

            return Page();
        }
    }
}

