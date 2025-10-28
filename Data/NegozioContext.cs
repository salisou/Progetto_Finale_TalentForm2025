using Microsoft.EntityFrameworkCore;
using GestioneNegozioApi.Models;

namespace GestioneNegozioApi.Data;

public class NegozioContext : DbContext
{
    public NegozioContext(DbContextOptions<NegozioContext> options) : base(options) { }

    public DbSet<Cliente> Clienti { get; set; }
    public DbSet<Prodotto> Prodotti { get; set; }
    public DbSet<Ordine> Ordini { get; set; }
    public DbSet<OrdineProdotto> OrdiniProdotti { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrdineProdotto>()
            .HasKey(op => new { op.OrdineId, op.ProdottoId });

        modelBuilder.Entity<OrdineProdotto>()
            .HasOne(op => op.Ordine)
            .WithMany(o => o.OrdiniProdotti)
            .HasForeignKey(op => op.OrdineId);

        modelBuilder.Entity<OrdineProdotto>()
            .HasOne(op => op.Prodotto)
            .WithMany(p => p.OrdiniProdotti)
            .HasForeignKey(op => op.ProdottoId);
    }
}
