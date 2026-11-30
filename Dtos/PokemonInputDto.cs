namespace PokedexApi.Dtos;

public record PokemonInputDto(
    string Nome,
    string TipoPrimario,
    string? TipoSecundario,
    int PontosDeVida,
    string Descricao,
    string? ImagemUrl = null);
