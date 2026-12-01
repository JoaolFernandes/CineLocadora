namespace LocadoraFilmes.Domain.Entities;

public class Genero
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;

    public ICollection<Filme> Filmes { get; set; } = new List<Filme>();
}