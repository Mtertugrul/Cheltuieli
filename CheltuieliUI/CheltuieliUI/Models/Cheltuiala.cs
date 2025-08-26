using CheltuieliUI.Implementation;

public class Cheltuiala
{
    public long Id { get; set; }
    public string Denumire { get; set; }
    public string Descriere { get; set; } = string.Empty;
    public decimal Suma { get; set; }
    public DateTime Data { get; set; }
    public long CategorieId { get; set; }

    // Bu navigation property gerekli
    public Categorie? Categorie { get; set; }

    public string? Moneda { get; set; }
}
