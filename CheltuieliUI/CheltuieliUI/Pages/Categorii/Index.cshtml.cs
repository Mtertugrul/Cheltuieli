using CheltuieliUI.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace CheltuieliUI.Pages.Categorii
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public IndexModel(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient();
        }

        public List<Categorie> Categorii { get; set; } = new();
        
        [BindProperty]
        public string NouaCategorie { get; set; }

        public async Task OnGetAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<List<Categorie>>("https://localhost:7068/api/categorii");
            if (response != null)
                Categorii = response;
        }

        public async Task<IActionResult> OnPostAdaugaAsync()
        {
            if (string.IsNullOrWhiteSpace(NouaCategorie))
                return RedirectToPage();

            var response = await _httpClient.PostAsJsonAsync("https://localhost:7068/api/categorii", new Categorie { Denumire = NouaCategorie });

            //BackendService

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostStergeAsync(long id)
        {
            await _httpClient.DeleteAsync($"https://localhost:7068/api/categorii/{id}");
            return RedirectToPage();
        }
    }
}

