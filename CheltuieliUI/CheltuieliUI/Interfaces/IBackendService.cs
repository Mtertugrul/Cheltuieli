using CheltuieliUI.Models;

namespace CheltuieliUI.Interfaces
{
    public interface IBackendService
    {
        Task<List<Cheltuiala>> GetCheltuieli();
        Task<Cheltuiala?> GetCheltuialaById(long id);
        Task<bool> AddCheltuiala(InsertCheltuialaRequest cheltuiala);
        Task<bool> UpdateCheltuiala(long id, Cheltuiala cheltuiala);
        Task<bool> DeleteCheltuiala(long id);
        Task<IEnumerable<object>> GetCategorii();
        Task<CheltuialaResponse> GetCheltuialaByIdAsync(int id);
        Task DeleteCheltuialaAsync(int id);
    }
}

