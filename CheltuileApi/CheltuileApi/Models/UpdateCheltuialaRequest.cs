namespace CheltuileApi.Models
{
    public class UpdateCheltuialaRequest
    {
        public int Id { get; set; }
        public string Denumire { get; set; }
        public decimal Suma { get; set; }
        public DateTime Data { get; set; }
        public string Descriere { get; set; }
        public int CategorieId { get; set; }
    }
}
