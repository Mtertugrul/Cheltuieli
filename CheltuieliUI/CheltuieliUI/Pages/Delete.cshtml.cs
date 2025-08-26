using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CheltuieliUI.Models;

namespace CheltuieliUI.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public DeleteModel(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient");
        }

        [BindProperty]
        public Cheltuiala Cheltuiala { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Cheltuiala = await _httpClient.GetFromJsonAsync<Cheltuiala>($"https://localhost:7068/api/Cheltuieli/{id}");

            if (Cheltuiala == null) return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Cheltuiala == null || Cheltuiala.Id == 0) return NotFound();

            var response = await _httpClient.DeleteAsync($"https://localhost:7068/api/Cheltuieli/{Cheltuiala.Id}");

            if (!response.IsSuccessStatusCode)
                ModelState.AddModelError("", "Eroare la stergere!");

            return RedirectToPage("/Index");
        }
    }
}
