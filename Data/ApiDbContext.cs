using Microsoft.EntityFrameworkCore;
using PokedexApi.Models;

namespace PokedexApi.Data;

public class ApiDbContext : DbContext
{
    public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
    {
    }

    public DbSet<Pokemon> Pokemons => Set<Pokemon>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pokemon>().HasData(
            new Pokemon { Id = 1,  Nome = "Bulbasaur",  TipoPrimario = "Planta",   TipoSecundario = "Veneno", PontosDeVida = 45,  Descricao = "Um Pokémon semente que carrega uma planta nas costas.",                        ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/1.png" },
            new Pokemon { Id = 2,  Nome = "Charmander", TipoPrimario = "Fogo",     TipoSecundario = null,     PontosDeVida = 39,  Descricao = "A chama de sua cauda indica seu estado de saúde.",                            ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/4.png" },
            new Pokemon { Id = 3,  Nome = "Squirtle",   TipoPrimario = "Água",     TipoSecundario = null,     PontosDeVida = 44,  Descricao = "Um Pokémon tartaruga que dispara água de sua boca.",                         ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/7.png" },
            new Pokemon { Id = 4,  Nome = "Pikachu",    TipoPrimario = "Elétrico", TipoSecundario = null,     PontosDeVida = 35,  Descricao = "Um Pokémon elétrico que armazena energia em suas bochechas.",                ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/25.png" },
            new Pokemon { Id = 5,  Nome = "Jigglypuff", TipoPrimario = "Normal",   TipoSecundario = "Fada",   PontosDeVida = 115, Descricao = "Um Pokémon fofinho que adormece os oponentes com sua canção.",               ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/39.png" },
            new Pokemon { Id = 6,  Nome = "Gengar",     TipoPrimario = "Fantasma", TipoSecundario = "Veneno", PontosDeVida = 60,  Descricao = "Um Pokémon fantasma que se esconde nas sombras e assusta os inimigos.",      ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/94.png" },
            new Pokemon { Id = 7,  Nome = "Eevee",      TipoPrimario = "Normal",   TipoSecundario = null,     PontosDeVida = 55,  Descricao = "Um Pokémon versátil que pode evoluir para diferentes formas.",               ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/133.png" },
            new Pokemon { Id = 8,  Nome = "Snorlax",    TipoPrimario = "Normal",   TipoSecundario = null,     PontosDeVida = 160, Descricao = "Um Pokémon preguiçoso que passa a maior parte do tempo dormindo.",           ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/143.png" },
            new Pokemon { Id = 9,  Nome = "Mewtwo",     TipoPrimario = "Psíquico", TipoSecundario = null,     PontosDeVida = 106, Descricao = "Um Pokémon lendário criado a partir do DNA de Mew.",                        ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/150.png" },
            new Pokemon { Id = 10, Nome = "Gyarados",   TipoPrimario = "Água",     TipoSecundario = "Voador", PontosDeVida = 95,  Descricao = "Um Pokémon feroz que evolui de Magikarp e causa destruição com sua força.", ImagemUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/130.png" }
        );
    }
}
