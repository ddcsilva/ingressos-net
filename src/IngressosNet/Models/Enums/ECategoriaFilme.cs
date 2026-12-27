namespace IngressosNet.Models.Enums;

public enum ECategoriaFilme
{
    Acao = 1,
    Comedia = 2,
    Drama = 3,
    Documentario = 4,
    Terror = 5,
    Animacao = 6,
    Ficcao = 7,
    Suspense = 8
}

public static class CategoriaExtensions
{
    public static string Titulo(this ECategoriaFilme categoria) => categoria switch
    {
        ECategoriaFilme.Acao => "Ação",
        ECategoriaFilme.Comedia => "Comédia",
        ECategoriaFilme.Documentario => "Documentário",
        ECategoriaFilme.Animacao => "Animação",
        ECategoriaFilme.Ficcao => "Ficção científica",
        _ => categoria.ToString()
    };
}
