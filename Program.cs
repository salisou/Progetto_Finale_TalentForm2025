using GestioneNegozioApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<NegozioContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("NegozioConnection") ?? "Data Source=negozio.db"));

var app = builder.Build();

// Apply migrations and seed DB
using (var scope = app.Services.CreateScope())
{
    NegozioContext db = scope.ServiceProvider.GetRequiredService<NegozioContext>();
    DbInitializer.Initialize(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "GestioneNegozio API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "Gestione Negozio API Docs";
        options.InjectStylesheet("/swagger-ui/custom.css");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
