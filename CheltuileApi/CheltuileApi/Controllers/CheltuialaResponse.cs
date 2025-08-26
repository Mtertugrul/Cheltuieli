namespace CheltuieliApi.Models
{
    public class CheltuialaResponse
    {
        public int Id { get; set; }
        public string Denumire { get; set; } = string.Empty;
        public decimal Suma { get; set; }
        public DateTime? Data { get; set; }
        public string Descriere { get; set; } = string.Empty;
        public int CategorieId { get; set; }
        public string CategorieNume { get; set; } = string.Empty;
    }
}
