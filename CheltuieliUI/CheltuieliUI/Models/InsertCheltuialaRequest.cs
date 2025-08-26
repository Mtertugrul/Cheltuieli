namespace CheltuieliUI.Models
{
    public class InsertCheltuialaRequest
    {
        public string? Denumire { get; set; }     
        public string? Descriere { get; set; }     
        public decimal Suma { get; set; }
        public DateTime? Data { get; set; }        
        public int CategorieId { get; set; }
    }
}
