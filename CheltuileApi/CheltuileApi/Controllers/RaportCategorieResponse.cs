public class RaportCategorieResponse
{
    public int Id { get; set; }
    public string Denumire { get; set; }
    public decimal Suma { get; set; }
    public DateTime Data { get; set; }
    public string Descriere { get; set; }
    public int CategorieId { get; set; }
    public string CategorieName { get; set; }
    public string? Moneda { get; set; }
}
