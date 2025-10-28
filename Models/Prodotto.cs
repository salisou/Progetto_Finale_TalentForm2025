namespace GestioneNegozioApi.Models;

public class Prodotto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Prezzo { get; set; }
    public List<OrdineProdotto> OrdiniProdotti { get; set; } = new();
}
