using GestioneNegozioApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GestioneNegozioApi.Data;

public static class DbInitializer
{
    public static void Initialize(NegozioContext context)
    {
        try
        {
            context.Database.Migrate();
        }
        catch
        {
            context.Database.EnsureCreated();
        }

        if (context.Prodotti.Any() || context.Clienti.Any()) return;

        var prodotti = new Prodotto[]
        {
            new Prodotto{ Nome = "Mouse", Prezzo = 19.99M },
            new Prodotto{ Nome = "Tastiera", Prezzo = 49.90M },
            new Prodotto{ Nome = "Monitor", Prezzo = 129.99M }
        };
        context.Prodotti.AddRange(prodotti);

        var clienti = new Cliente[]
        {
            new Cliente{ Nome = "Marco Rossi", Email = "marco@example.com" },
            new Cliente{ Nome = "Anna Bianchi", Email = "anna@example.com" }
        };
        context.Clienti.AddRange(clienti);
        context.SaveChanges();

        var ordine = new Ordine { ClienteId = clienti.First().Id, DataOrdine = DateTime.Now };
        ordine.OrdiniProdotti.Add(new OrdineProdotto { ProdottoId = prodotti[0].Id, Quantita = 2 });
        context.Ordini.Add(ordine);
        context.SaveChanges();
    }
}
