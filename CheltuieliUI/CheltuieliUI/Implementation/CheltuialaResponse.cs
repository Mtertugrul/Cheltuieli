namespace CheltuieliUI.Models
{
    public class CheltuialaResponse
    {
        public int Id { get; set; }
        public string Denumire { get; set; }
        public string Descriere { get; set; }
        public decimal Suma { get; set; }
        public DateTime Data { get; set; }
        public int CategorieId { get; set; }
        public string CategorieNume { get; set; }
    }
}
