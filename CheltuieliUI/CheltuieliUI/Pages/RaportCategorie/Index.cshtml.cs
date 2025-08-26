using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CheltuieliUI.Pages.RaportCategorie
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _http;

        public IndexModel(IHttpClientFactory factory)
        {
            _http = factory.CreateClient(); // Program.cs’de base address verdin ya da tam URL kullan
        }

        // Form binding
        [BindProperty] public int? CategorieId { get; set; }
        [BindProperty] public DateTime? StartDate { get; set; }
        [BindProperty] public DateTime? EndDate { get; set; }

        // UI data
        public List<SelectListItem> CategoriiList { get; set; } = new();
        public RaportResult? Result { get; set; }

        public async Task OnGetAsync()
        {
            await LoadCategoriiAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCategoriiAsync();

            // API'den tüm cheltuieli çek
            // (BaseAddress ayarl? de?ilse TAM URL yaz: "https://localhost:7068/api/cheltuieli")
            var cheltuieli = await _http.GetFromJsonAsync<List<CheltuialaDto>>("https://localhost:7068/api/cheltuieli")
                              ?? new List<CheltuialaDto>();

            // filtreler
            var q = cheltuieli.AsQueryable();

            if (CategorieId.HasValue)
                q = q.Where(x => x.CategorieId == CategorieId.Value);

            if (StartDate.HasValue)
                q = q.Where(x => x.Data.Date >= StartDate.Value.Date);

            if (EndDate.HasValue)
                q = q.Where(x => x.Data.Date <= EndDate.Value.Date);

            // Sonuç
            var list = q.ToList();
            Result = new RaportResult
            {
                TotalCount = list.Count,
                TotalAmount = list.Sum(x => x.Suma)
            };

            return Page();
        }

        private async Task LoadCategoriiAsync()
        {
            // Kategori listesi
            var categorii = await _http.GetFromJsonAsync<List<CategorieDto>>("https://localhost:7068/api/categorii")
                           ?? new List<CategorieDto>();

            CategoriiList = categorii
                .OrderBy(c => c.Denumire)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Denumire })
                .ToList();
        }

        // DTO'lar
        public class CategorieDto
        {
            public int Id { get; set; }
            public string Denumire { get; set; } = "";
        }

        public class CheltuialaDto
        {
            public long Id { get; set; }
            public string Denumire { get; set; } = "";
            public string Descriere { get; set; } = "";
            public decimal Suma { get; set; }
            public DateTime Data { get; set; }
            public int CategorieId { get; set; }
        }

        public class RaportResult
        {
            public int TotalCount { get; set; }
            public decimal TotalAmount { get; set; }
        }
    }
}
