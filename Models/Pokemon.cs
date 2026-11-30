namespace PokedexApi.Models;

public class Pokemon
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string TipoPrimario { get; set; } = string.Empty;
    public string? TipoSecundario { get; set; }
    public int PontosDeVida { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? ImagemUrl { get; set; }
}
