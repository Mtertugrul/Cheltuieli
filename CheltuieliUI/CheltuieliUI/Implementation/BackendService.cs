using CheltuieliUI.Interfaces;
using CheltuieliUI.Models;
namespace CheltuieliUI.Implementation
{
    public class BackendService : IBackendService
    {
        private readonly HttpClient _httpClient;

        public BackendService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7068/");
        }

        public async Task<List<Cheltuiala>> GetCheltuieli()
        {
            List<Cheltuiala>? result = await _httpClient.GetFromJsonAsync<List<Cheltuiala>>("api/cheltuieli");
            return NewMethod(result);
        }

        private static List<Cheltuiala> NewMethod(List<Cheltuiala>? result)
        {
            return result ?? new List<Cheltuiala>();
        }

        public async Task<Cheltuiala?> GetCheltuialaById(long id)
        {
            return await _httpClient.GetFromJsonAsync<Cheltuiala>($"api/cheltuieli/{id}");
        }

        public async Task<bool> AddCheltuiala(InsertCheltuialaRequest cheltuiala)
        {
            var response = await _httpClient.PostAsJsonAsync("api/cheltuieli", cheltuiala);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateCheltuiala(long id, Cheltuiala cheltuiala)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/cheltuieli/{id}", cheltuiala);
            return response.IsSuccessStatusCode;
        }


        public async Task<bool> DeleteCheltuiala(long id)
        {
            var response = await _httpClient.DeleteAsync($"api/cheltuieli/{id}");
            return response.IsSuccessStatusCode;
        }

        public Task<IEnumerable<object>> GetCategorii()
        {
            throw new NotImplementedException();
        }

        public Task<CheltuialaResponse> GetCheltuialaByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task DeleteCheltuialaAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
