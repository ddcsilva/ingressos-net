using System.ComponentModel.DataAnnotations;

namespace IngressosNet.Models;

public class Ficha
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Use de 3 a 80 caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Preencha a descrição.")]
    [MaxLength(1500, ErrorMessage = "Use até 1.500 caracteres.")]
    public string Descricao { get; set; } = "";

    [RegularExpression(@"https://[^\s]+", ErrorMessage = "Use um endereço HTTPS.")]
    public string? FotoDoPerfil { get; set; }

    public List<Filme> Filmes { get; init; } = [];
}
