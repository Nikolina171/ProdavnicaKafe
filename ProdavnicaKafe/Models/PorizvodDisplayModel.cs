using ProdavnicaKafe.Models.BO;

public class ProizvodDisplayModel
{
    public IEnumerable<ProizvodBO>? Proizvodi { get; set; }
    public IEnumerable<KategorijaBO>? Kategorije { get; set; }
    public string? SearchTerm { get; set; }
    public int KategorijaID { get; set; }
}
