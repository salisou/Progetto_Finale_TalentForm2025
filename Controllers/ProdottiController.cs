using GestioneNegozioApi.Data;
using GestioneNegozioApi.DTOs;
using GestioneNegozioApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestioneNegozioApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProdottiController : ControllerBase
{
    private readonly NegozioContext _context;
    public ProdottiController(NegozioContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdottoDto>>> Get()
    {
        var prodotti = await _context.Prodotti
            .Select(p => new ProdottoDto { Id = p.Id, Nome = p.Nome, Prezzo = p.Prezzo })
            .ToListAsync();
        return Ok(prodotti);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProdottoDto>> Get(int id)
    {
        var p = await _context.Prodotti.FindAsync(id);
        if (p == null) return NotFound();
        var dto = new ProdottoDto { Id = p.Id, Nome = p.Nome, Prezzo = p.Prezzo };
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<ProdottoDto>> Post(ProdottoDto dto)
    {
        var prodotto = new Prodotto { Nome = dto.Nome, Prezzo = dto.Prezzo };
        _context.Prodotti.Add(prodotto);
        await _context.SaveChangesAsync();
        dto.Id = prodotto.Id;
        return CreatedAtAction(nameof(Get), new { id = prodotto.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, ProdottoDto dto)
    {
        if (id != dto.Id) return BadRequest();
        var p = await _context.Prodotti.FindAsync(id);
        if (p == null) return NotFound();
        p.Nome = dto.Nome;
        p.Prezzo = dto.Prezzo;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _context.Prodotti.FindAsync(id);
        if (p == null) return NotFound();
        _context.Prodotti.Remove(p);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
