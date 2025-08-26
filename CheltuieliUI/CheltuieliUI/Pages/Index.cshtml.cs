using CheltuieliUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CheltuieliUI.Pages;

public class IndexModel : PageModel
{
    private readonly HttpClient _http;

    public IndexModel(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("ApiClient"); 
    }

    // ==== FILTRE ====
    [BindProperty(SupportsGet = true)] public long? SelectedCategorieIdRpt { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? StartDateRpt { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? EndDateRpt { get; set; }
    [BindProperty(SupportsGet = true)] public string Sortare { get; set; } = "date_desc";

    // ==== MONEDA ====
    [BindProperty(SupportsGet = true)] public string Moneda { get; set; } = "LEI";
    public string MonedaSimbol => Moneda switch
    {
        "EUR" => "€",
        "USD" => "$",
        _ => "Lei"
    };

    private const decimal EUR_RON = 5.00m;
    private const decimal USD_RON = 4.60m;

    private decimal ConvertFromLei(decimal sumaLei) => Moneda switch
    {
        "EUR" => Math.Round(sumaLei / EUR_RON, 2),
        "USD" => Math.Round(sumaLei / USD_RON, 2),
        _ => sumaLei
    };

    public List<SelectListItem> CategorieOptionsRpt { get; set; } = new();
    public List<RapoarteRow> FiltrateRpt { get; set; } = new();
    public decimal TotalSumaRpt => FiltrateRpt.Sum(x => x.Suma);

    public class RapoarteRow
    {
        public long Id { get; set; }
        public DateTime? Data { get; set; }
        public long CategorieId { get; set; }
        public string CategorieNume { get; set; } = "";
        public string Denumire { get; set; } = "";      
        public string Descriere { get; set; } = "";
        public decimal Suma { get; set; }
    }

    public async Task OnGetAsync()
    {
        await LoadRaportWidgetAsync();
    }

    private async Task LoadRaportWidgetAsync()
    {
        List<Categorie> categorii = await _http.GetFromJsonAsync<List<Categorie>>("https://localhost:7068/api/categorii")
                       ?? new List<Categorie>();

        CategorieOptionsRpt = categorii
            .OrderBy(c => c.Denumire)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Denumire
            }).ToList();

        var cheltuieli = await _http.GetFromJsonAsync<List<Cheltuiala>>("https://localhost:7068/api/cheltuieli")
                          ?? new List<Cheltuiala>();

        var q = cheltuieli.AsQueryable();

        if (SelectedCategorieIdRpt.HasValue)
            q = q.Where(x => x.CategorieId == SelectedCategorieIdRpt.Value);

        if (StartDateRpt.HasValue)
            q = q.Where(x => x.Data >= StartDateRpt.Value);

        if (EndDateRpt.HasValue)
            q = q.Where(x => x.Data <= EndDateRpt.Value);

        q = Sortare switch
        {
            "date_asc" => q.OrderBy(x => x.Data),
            "suma_desc" => q.OrderByDescending(x => x.Suma).ThenByDescending(x => x.Data),
            "suma_asc" => q.OrderBy(x => x.Suma).ThenByDescending(x => x.Data),
            "cat_az" => q.OrderBy(x => x.CategorieId).ThenByDescending(x => x.Data),
            _ => q.OrderByDescending(x => x.Data)
        };

        var catMap = categorii.ToDictionary(c => c.Id, c => c.Denumire);

        FiltrateRpt = q
            .Select(x => new RapoarteRow
            {
                Id = x.Id,
                Data = x.Data,
                CategorieId = x.CategorieId,
                CategorieNume = catMap.ContainsKey(x.CategorieId) ? catMap[x.CategorieId] : "",
                Denumire = x.Denumire ?? "",    
                Descriere = x.Descriere ?? "",
                Suma = ConvertFromLei(x.Suma)
            }).ToList();
    }
}
