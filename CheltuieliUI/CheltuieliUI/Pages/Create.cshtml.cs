using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CheltuieliUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CheltuieliUI.Pages
{
    public class CreateModel : PageModel
    {
        private readonly HttpClient _http;

        public CreateModel(IHttpClientFactory factory)
        {
            _http = factory.CreateClient();
        }

        // --- Form alanlari ---
        [BindProperty] public string Denumire { get; set; } = string.Empty;
        [BindProperty] public string? Descriere { get; set; }
        [BindProperty] public decimal Suma { get; set; } = 0m;
        [BindProperty] public string Moneda { get; set; } = "RON"; 
        [BindProperty] public DateTime? Data { get; set; }
        [BindProperty] public long CategorieId { get; set; }

        public List<SelectListItem> CategorieOptions { get; set; } = new();

        // Basit ornek kurlar (baz para birimi: RON)
        private const decimal EUR_RON = 5.00m; 
        private const decimal USD_RON = 4.60m; 

        private decimal ToRon(decimal value, string moneda) =>
            moneda switch
            {
                "EUR" => Math.Round(value * EUR_RON, 2),
                "USD" => Math.Round(value * USD_RON, 2),
                _ => value 
            };

        public async Task OnGetAsync()
        {
            // Kategori listesi
            var cats = await _http.GetFromJsonAsync<List<Categorie>>("https://localhost:7068/api/categorii")
                       ?? new List<Categorie>();

            CategorieOptions = cats
                .OrderBy(c => c.Denumire)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Denumire })
                .ToList();

            Data ??= DateTime.Today;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (CategorieId == 0)
                ModelState.AddModelError(nameof(CategorieId), "Selecteaza o categorie.");

            if (!ModelState.IsValid)
            {
                await OnGetAsync(); // dropdown yeniden doldurulsun
                return Page();
            }

            var req = new InsertCheltuialaRequest
            {
                Denumire = Denumire,
                Descriere = Descriere ?? string.Empty,
                Suma = ToRon(Suma, Moneda),
                Data = Data ?? DateTime.Today,
                CategorieId = (int)CategorieId
            };

            var resp = await _http.PostAsJsonAsync("https://localhost:7068/api/cheltuieli", req);
            if (!resp.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Salvarea a esuat. Lasa-ma sa incerc din nou.");
                await OnGetAsync();
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}
