namespace GestioneNegozioApi.Models;

public class OrdineProdotto
{
    public int OrdineId { get; set; }
    public Ordine? Ordine { get; set; }
    public int ProdottoId { get; set; }
    public Prodotto? Prodotto { get; set; }
    public int Quantita { get; set; } = 1;
}
