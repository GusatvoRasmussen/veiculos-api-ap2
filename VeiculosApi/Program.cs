using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=veiculos.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () =>
{
    return "API de Veículos - Minimal API com .NET";
});

app.MapGet("/status", () =>
{
    return Results.Ok(new
    {
        status = "online",
        mensagem = "API funcionando",
        dataHora = DateTime.Now
    });
});

app.MapGet("/veiculos", async (AppDbContext db) =>
{
    var veiculos = await db.Veiculos.ToListAsync();

    return Results.Ok(veiculos);
});

app.MapGet("/veiculos/{id}", async (int id, AppDbContext db) =>
{
    var veiculo = await db.Veiculos.FindAsync(id);

    if (veiculo == null)
    {
        return Results.NotFound("Veículo não encontrado.");
    }

    return Results.Ok(veiculo);
});

app.MapPost("/veiculos", async (Veiculo veiculo, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(veiculo.Modelo))
    {
        return Results.BadRequest("O modelo é obrigatório.");
    }

    db.Veiculos.Add(veiculo);

    await db.SaveChangesAsync();

    return Results.Created($"/veiculos/{veiculo.Id}", veiculo);
});

app.MapPut("/veiculos/{id}", async (int id, Veiculo dadosAtualizados, AppDbContext db) =>
{
    var veiculo = await db.Veiculos.FindAsync(id);

    if (veiculo == null)
    {
        return Results.NotFound("Veículo não encontrado.");
    }

    veiculo.Modelo = dadosAtualizados.Modelo;
    veiculo.Marca = dadosAtualizados.Marca;
    veiculo.Ano = dadosAtualizados.Ano;
    veiculo.Disponivel = dadosAtualizados.Disponivel;
    veiculo.DataCadastro = dadosAtualizados.DataCadastro;

    await db.SaveChangesAsync();

    return Results.Ok(veiculo);
});

app.MapDelete("/veiculos/{id}", async (int id, AppDbContext db) =>
{
    var veiculo = await db.Veiculos.FindAsync(id);

    if (veiculo == null)
    {
        return Results.NotFound("Veículo não encontrado.");
    }

    db.Veiculos.Remove(veiculo);

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();