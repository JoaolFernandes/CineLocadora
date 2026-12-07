namespace LocadoraFilmes.Domain.Entities;

public class Filme
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int AnoLancamento { get; set; }
    public decimal ValorDiaria { get; set; }
    public int EstoqueDisponivel { get; set; }
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

    public int GeneroId { get; set; }
    public Genero? Genero { get; set; }
}