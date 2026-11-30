using Microsoft.EntityFrameworkCore;
using PokedexApi.Data;
using PokedexApi.Dtos;
using PokedexApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Aplica automaticamente as migrations pendentes ao inicializar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    db.Database.Migrate();
}

app.UseCors();

// Se a requisição for para a raiz e não solicitar HTML explicitamente (ex: Bruno/Postman), retorna o status JSON da API
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" && !context.Request.Headers.Accept.ToString().Contains("text/html"))
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new { mensagem = "A Pokédex API está no ar!" });
        return;
    }
    await next();
});

// Serve os arquivos estáticos do frontend da pasta wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// Endpoint de status da API
app.MapGet("/api", () => Results.Ok(new { mensagem = "A Pokédex API está no ar!" }));

// CRUD da coleção Pokemon com persistência no banco SQLite via EF Core
app.MapGet("/api/pokemon", async (ApiDbContext db) =>
{
    var pokemons = await db.Pokemons.AsNoTracking().ToListAsync();
    var resposta = pokemons.Select(pokemon => ToDto(pokemon));
    return Results.Ok(resposta);
});

app.MapGet("/api/pokemon/{id:int}", async (int id, ApiDbContext db) =>
{
    var pokemon = await db.Pokemons.FindAsync(id);
    return pokemon is null
        ? Results.NotFound(new { mensagem = "Pokémon não encontrado." })
        : Results.Ok(ToDto(pokemon));
});

app.MapPost("/api/pokemon", async (PokemonInputDto entrada, ApiDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(entrada.Nome))
        return Results.BadRequest(new { mensagem = "O nome do Pokémon é obrigatório." });

    if (string.IsNullOrWhiteSpace(entrada.TipoPrimario))
        return Results.BadRequest(new { mensagem = "O tipo primário é obrigatório." });

    if (entrada.PontosDeVida <= 0)
        return Results.BadRequest(new { mensagem = "Os pontos de vida devem ser maiores que zero." });

    if (string.IsNullOrWhiteSpace(entrada.Descricao))
        return Results.BadRequest(new { mensagem = "A descrição é obrigatória." });

    var pokemon = new Pokemon
    {
        Nome = entrada.Nome.Trim(),
        TipoPrimario = entrada.TipoPrimario.Trim(),
        TipoSecundario = string.IsNullOrWhiteSpace(entrada.TipoSecundario) ? null : entrada.TipoSecundario.Trim(),
        PontosDeVida = entrada.PontosDeVida,
        Descricao = entrada.Descricao.Trim(),
        ImagemUrl = string.IsNullOrWhiteSpace(entrada.ImagemUrl) ? null : entrada.ImagemUrl.Trim()
    };

    db.Pokemons.Add(pokemon);
    await db.SaveChangesAsync();

    return Results.Created($"/api/pokemon/{pokemon.Id}", ToDto(pokemon));
});

app.MapPut("/api/pokemon/{id:int}", async (int id, PokemonInputDto entrada, ApiDbContext db) =>
{
    var pokemon = await db.Pokemons.FindAsync(id);
    if (pokemon is null)
        return Results.NotFound(new { mensagem = "Pokémon não encontrado." });

    if (string.IsNullOrWhiteSpace(entrada.Nome))
        return Results.BadRequest(new { mensagem = "O nome do Pokémon é obrigatório." });

    if (string.IsNullOrWhiteSpace(entrada.TipoPrimario))
        return Results.BadRequest(new { mensagem = "O tipo primário é obrigatório." });

    if (entrada.PontosDeVida <= 0)
        return Results.BadRequest(new { mensagem = "Os pontos de vida devem ser maiores que zero." });

    if (string.IsNullOrWhiteSpace(entrada.Descricao))
        return Results.BadRequest(new { mensagem = "A descrição é obrigatória." });

    pokemon.Nome = entrada.Nome.Trim();
    pokemon.TipoPrimario = entrada.TipoPrimario.Trim();
    pokemon.TipoSecundario = string.IsNullOrWhiteSpace(entrada.TipoSecundario) ? null : entrada.TipoSecundario.Trim();
    pokemon.PontosDeVida = entrada.PontosDeVida;
    pokemon.Descricao = entrada.Descricao.Trim();

    if (!string.IsNullOrWhiteSpace(entrada.ImagemUrl))
    {
        pokemon.ImagemUrl = entrada.ImagemUrl.Trim();
    }

    await db.SaveChangesAsync();

    return Results.Ok(ToDto(pokemon));
});

app.MapDelete("/api/pokemon/{id:int}", async (int id, ApiDbContext db) =>
{
    var pokemon = await db.Pokemons.FindAsync(id);
    if (pokemon is null)
        return Results.NotFound(new { mensagem = "Pokémon não encontrado." });

    db.Pokemons.Remove(pokemon);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();

// Função auxiliar de mapeamento para DTO
static PokemonDto ToDto(Pokemon pokemon) => new(
    pokemon.Id,
    pokemon.Nome,
    pokemon.TipoPrimario,
    pokemon.TipoSecundario,
    pokemon.PontosDeVida,
    pokemon.Descricao,
    string.IsNullOrWhiteSpace(pokemon.ImagemUrl)
        ? $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{pokemon.Id}.png"
        : pokemon.ImagemUrl);
