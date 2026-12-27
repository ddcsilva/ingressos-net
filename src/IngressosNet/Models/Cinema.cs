namespace IngressosNet.Models;

public sealed class Cinema : Entity
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public List<Filme> Filmes { get; set; } = [];
}
