namespace PokedexApi.Dtos;

public record PokemonDto(
    int Id,
    string Nome,
    string TipoPrimario,
    string? TipoSecundario,
    int PontosDeVida,
    string Descricao,
    string? ImagemUrl);
