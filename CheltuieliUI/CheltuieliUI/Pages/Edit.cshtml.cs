using CheltuieliUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;
using System.Net.Http.Json;

namespace CheltuieliUI.Pages
{
    public class EditModel : PageModel
    {
        private readonly HttpClient _http;

        public EditModel(HttpClient httpClient)
        {
            httpClient.BaseAddress = new Uri("https://localhost:7068/");
            _http = httpClient;
        }

        [BindProperty] public long Id { get; set; }
        [BindProperty] public string Denumire { get; set; } = string.Empty;
        [BindProperty] public string Descriere { get; set; }
        [BindProperty] public decimal Suma { get; set; } = 0;
        [BindProperty] public string Moneda { get; set; } = "RON";
        [BindProperty] public DateTime? Data { get; set; }
        [BindProperty] public long CategorieId { get; set; }
        public List<SelectListItem> CategorieOptions { get; set; } = new();


        public async Task<IActionResult> OnGetAsync(long id)
        {
            var categorii = await _http.GetFromJsonAsync<List<Categorie>>("api/Categorii");
            CategorieOptions = categorii.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Denumire
            }).ToList();

            var cheltuiala = await _http.GetFromJsonAsync<Cheltuiala>($"api/Cheltuieli/{id}");
            if (cheltuiala == null)
                return NotFound();

            // 3. Sayfa property'lerine aktar
            Id = cheltuiala.Id;
            Denumire = cheltuiala.Denumire;
            Descriere = cheltuiala.Descriere;
            Suma = cheltuiala.Suma;
            Moneda = cheltuiala.Moneda;
            Data = cheltuiala.Data;
            CategorieId = cheltuiala.CategorieId;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var request = new
            {
                Denumire = Denumire,
                Descriere = Descriere,
                Suma = Suma,
                Data = Data,
                CategorieId = (int)CategorieId,
                Id = Id
            };

            var response = await _http.PutAsJsonAsync($"api/cheltuieli/{Id}", request);
            if (!response.IsSuccessStatusCode)
                return BadRequest();

            return RedirectToPage("/Index");
        }
    }
}
