using GestioneNegozioApi.Data;
using GestioneNegozioApi.DTOs;
using GestioneNegozioApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestioneNegozioApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdiniController : ControllerBase
{
    private readonly NegozioContext _context;
    public OrdiniController(NegozioContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdineDto>>> Get()
    {
        var ordini = await _context.Ordini
            .Include(o => o.Cliente)
            .Include(o => o.OrdiniProdotti).ThenInclude(op => op.Prodotto)
            .ToListAsync();

        var dtos = ordini.Select(o =>
        {
            var dto = new OrdineDto
            {
                Id = o.Id,
                DataOrdine = o.DataOrdine,
                ClienteNome = o.Cliente?.Nome ?? string.Empty,
                Dettagli = o.OrdiniProdotti.Select(op => new OrdineDettaglioDto
                {
                    ProdottoNome = op.Prodotto?.Nome ?? string.Empty,
                    Prezzo = op.Prodotto?.Prezzo ?? 0,
                    Quantita = op.Quantita
                }).ToList()
            };
            dto.TotaleOrdine = dto.Dettagli.Sum(d => d.Prezzo * d.Quantita);
            return dto;
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrdineDto>> Get(int id)
    {
        var o = await _context.Ordini
            .Include(ord => ord.Cliente)
            .Include(ord => ord.OrdiniProdotti).ThenInclude(op => op.Prodotto)
            .FirstOrDefaultAsync(ord => ord.Id == id);

        if (o == null) return NotFound();

        var dto = new OrdineDto
        {
            Id = o.Id,
            DataOrdine = o.DataOrdine,
            ClienteNome = o.Cliente?.Nome ?? string.Empty,
            Dettagli = o.OrdiniProdotti.Select(op => new OrdineDettaglioDto
            {
                ProdottoNome = op.Prodotto?.Nome ?? string.Empty,
                Prezzo = op.Prodotto?.Prezzo ?? 0,
                Quantita = op.Quantita
            }).ToList()
        };
        dto.TotaleOrdine = dto.Dettagli.Sum(d => d.Prezzo * d.Quantita);

        return Ok(dto);
    }

    [HttpPost("crea")]
    public async Task<ActionResult<OrdineDto>> Crea([FromBody] CreaOrdineDto dto)
    {
        var cliente = await _context.Clienti.FindAsync(dto.ClienteId);
        if (cliente == null) return BadRequest("Cliente non trovato.");

        var ordine = new Ordine { ClienteId = dto.ClienteId };
        foreach (var item in dto.Prodotti)
        {
            var prod = await _context.Prodotti.FindAsync(item.ProdottoId);
            if (prod == null) return BadRequest($"Prodotto {item.ProdottoId} non trovato.");

            ordine.OrdiniProdotti.Add(new OrdineProdotto { ProdottoId = item.ProdottoId, Quantita = item.Quantita });
        }

        _context.Ordini.Add(ordine);
        await _context.SaveChangesAsync();

        // build response DTO
        var created = await _context.Ordini
            .Include(o => o.Cliente)
            .Include(o => o.OrdiniProdotti).ThenInclude(op => op.Prodotto)
            .FirstOrDefaultAsync(o => o.Id == ordine.Id);

        var outDto = new OrdineDto
        {
            Id = created.Id,
            DataOrdine = created.DataOrdine,
            ClienteNome = created.Cliente?.Nome ?? string.Empty,
            Dettagli = created.OrdiniProdotti.Select(op => new OrdineDettaglioDto
            {
                ProdottoNome = op.Prodotto?.Nome ?? string.Empty,
                Prezzo = op.Prodotto?.Prezzo ?? 0,
                Quantita = op.Quantita
            }).ToList()
        };
        outDto.TotaleOrdine = outDto.Dettagli.Sum(d => d.Prezzo * d.Quantita);

        return CreatedAtAction(nameof(Get), new { id = outDto.Id }, outDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ordine = await _context.Ordini.FindAsync(id);
        if (ordine == null) return NotFound();
        _context.Ordini.Remove(ordine);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
