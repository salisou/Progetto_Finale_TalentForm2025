namespace GestioneNegozioApi.DTOs;

public class OrdineDettaglioDto
{
    public string ProdottoNome { get; set; } = string.Empty;
    public decimal Prezzo { get; set; }
    public int Quantita { get; set; }
}

public class OrdineDto
{
    public int Id { get; set; }
    public DateTime DataOrdine { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public List<OrdineDettaglioDto> Dettagli { get; set; } = new();
    public decimal TotaleOrdine { get; set; }
}

public class CreaOrdineDto
{
    public int ClienteId { get; set; }
    public List<ProdottoQuantitaDto> Prodotti { get; set; } = new();
}

public class ProdottoQuantitaDto
{
    public int ProdottoId { get; set; }
    public int Quantita { get; set; } = 1;
}
