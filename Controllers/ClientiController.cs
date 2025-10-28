using GestioneNegozioApi.Data;
using GestioneNegozioApi.DTOs;
using GestioneNegozioApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestioneNegozioApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientiController : ControllerBase
{
    private readonly NegozioContext _context;
    public ClientiController(NegozioContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteDto>>> Get()
    {
        var clienti = await _context.Clienti
            .Select(c => new ClienteDto { Id = c.Id, Nome = c.Nome, Email = c.Email })
            .ToListAsync();
        return Ok(clienti);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClienteDto>> Get(int id)
    {
        var c = await _context.Clienti.FindAsync(id);
        if (c == null) return NotFound();
        var dto = new ClienteDto { Id = c.Id, Nome = c.Nome, Email = c.Email };
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Post(ClienteDto dto)
    {
        var cliente = new Cliente { Nome = dto.Nome, Email = dto.Email };
        _context.Clienti.Add(cliente);
        await _context.SaveChangesAsync();
        dto.Id = cliente.Id;
        return CreatedAtAction(nameof(Get), new { id = cliente.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, ClienteDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var cliente = await _context.Clienti.FindAsync(id);
        if (cliente == null) return NotFound();

        cliente.Nome = dto.Nome;
        cliente.Email = dto.Email;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _context.Clienti.FindAsync(id);
        if (cliente == null) return NotFound();
        _context.Clienti.Remove(cliente);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
