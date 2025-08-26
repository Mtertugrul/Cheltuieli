public class Cheltuiala
{
    public int Id { get; set; }
    public string Descriere { get; set; }
    public decimal Suma { get; set; }
    public DateTime Data { get; set; }
    public int CategorieId { get; set; }
    public string Denumire { get; set; }  // JOIN sonucu
}
