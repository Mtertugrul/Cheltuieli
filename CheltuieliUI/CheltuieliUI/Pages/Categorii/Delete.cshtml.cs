using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Threading.Tasks;

namespace CheltuieliUI.Pages.Categorii
{
    public class DeleteModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public DeleteModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"https://localhost:7068/api/categorii/{id}");
            if (response.IsSuccessStatusCode)
            {
                return new JsonResult(new { success = true });
            }
            return BadRequest("Eroare la stergere.");
        }
    }
}
