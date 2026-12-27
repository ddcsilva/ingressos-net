namespace IngressosNet.Models;

public abstract class Pessoa : Entity
{
    public string? FotoDoPerfil { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public string Biografia { get; set; } = string.Empty;
}
