using System.ComponentModel.DataAnnotations;
using IngressosNet.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace IngressosNet.Models;

public class FilmeForm
{
    [BindNever]
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o título."), MaxLength(120, ErrorMessage = "Use até 120 caracteres no título.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe a sinopse."), MaxLength(2000, ErrorMessage = "Use até 2.000 caracteres na sinopse.")]
    public string Sinopse { get; set; } = "";

    [RegularExpression(@"(https://\S+|/cartazes/[a-z-]+\.svg)", ErrorMessage = "Use um endereço HTTPS ou um cartaz local.")]
    public string? UrlDaImagem { get; set; }

    [Required(ErrorMessage = "Informe o preço.")]
    [RegularExpression(@"[0-9]{1,4}([,.][0-9]{1,2})?", ErrorMessage = "Informe o preço com até duas casas decimais.")]
    public string Preco { get; set; } = "";

    public ECategoriaFilme Categoria { get; set; } = ECategoriaFilme.Drama;
    public DateTime Inicio { get; set; } = DateTime.Today;
    public DateTime Fim { get; set; } = DateTime.Today.AddDays(30);
    public int CinemaId { get; set; }
    public int ProdutorId { get; set; }
    public int[] Elenco { get; set; } = [];

    [BindNever]
    public SelectList? Cinemas { get; set; }
    [BindNever]
    public SelectList? Produtores { get; set; }
    [BindNever]
    public List<Ator> Atores { get; set; } = [];
}

public record Programacao(List<Filme> Filmes, string Filtro, string? Busca);
