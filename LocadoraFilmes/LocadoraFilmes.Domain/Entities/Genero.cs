namespace LocadoraFilmes.Domain.Entities;

public class Genero
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

    public ICollection<Filme> Filmes { get; set; } = new List<Filme>();
}