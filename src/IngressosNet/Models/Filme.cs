using IngressosNet.Models.Enums;

namespace IngressosNet.Models;

public sealed class Filme : Entity
{
    public string Nome { get; set; } = string.Empty;
    public string Sinopse { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public string UrlDaImagem { get; set; } = string.Empty;
    public DateTime DataDeLancamento { get; set; }
    public DateTime DataDeEncerramento { get; set; }
    public ECategoriaFilme Categoria { get; set; }
    public bool EmCartaz(DateTime data) => DataDeLancamento.Date <= data.Date && data.Date <= DataDeEncerramento.Date;

    // Relacionamentos
    public List<AtorFilme> AtoresFilmes { get; set; } = [];

    public int CinemaId { get; set; }
    public Cinema Cinema { get; set; } = null!;

    public int ProdutorId { get; set; }
    public Produtor Produtor { get; set; } = null!;
}
