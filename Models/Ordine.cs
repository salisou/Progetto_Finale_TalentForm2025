namespace GestioneNegozioApi.Models;

public class Ordine
{
    public int Id { get; set; }
    public DateTime DataOrdine { get; set; } = DateTime.Now;
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public List<OrdineProdotto> OrdiniProdotti { get; set; } = new();
}
