using IngressosNet.Models;
using IngressosNet.Models.Enums;

namespace IngressosNet.Data;

public static class AppDbInitializer
{
    public static async Task SeedAsync(IngressosNetContext db)
    {
        if (db.Cinemas.Any() || db.Atores.Any() || db.Produtores.Any()) return;

        var luz = new Cinema { Nome = "Cine Luz", Descricao = "Um antigo teatro no centro, com duas salas e projeção em película." };
        var prisma = new Cinema { Nome = "Cine Prisma", Descricao = "Três salas com som imersivo ao lado da estação central." };
        var cais = new Cinema { Nome = "Cinema do Cais", Descricao = "Cinema de rua no porto, com sessões ao ar livre aos sábados." };
        var ana = new Produtor { NomeCompleto = "Ana Lins", Biografia = "Produz ficção científica e curtas experimentais em Recife." };
        var davi = new Produtor { NomeCompleto = "Davi Campos", Biografia = "Produtor de cinema independente e documentários sobre cidades brasileiras." };
        var bia = new Produtor { NomeCompleto = "Bia Porto", Biografia = "Trabalha com animação, desenho de som e produção de longas." };
        var ines = new Ator { NomeCompleto = "Inês Alves", Biografia = "Atriz e diretora de teatro. Estreou nas telas em uma comédia de estrada." };
        var luiz = new Ator { NomeCompleto = "Luiz Prado", Biografia = "Ator, músico e dublador de filmes de animação." };
        var lino = new Ator { NomeCompleto = "Lino Sá", Biografia = "Começou no circo e hoje atua em suspenses e filmes de ação." };
        var clara = new Ator { NomeCompleto = "Clara Motta", Biografia = "Atriz de cinema e roteirista de curtas de ficção." };
        var hoje = DateTime.Today;

        void Filme(string titulo, string arte, ECategoriaFilme categoria, string sinopse,
            decimal preco, int inicio, int fim, Cinema cinema, Produtor produtor, params Ator[] elenco)
        {
            db.Filmes.Add(new Filme
            {
                Nome = titulo, UrlDaImagem = $"/cartazes/{arte}.svg", Categoria = categoria,
                Sinopse = sinopse, Preco = preco, DataDeLancamento = hoje.AddDays(inicio),
                DataDeEncerramento = hoje.AddDays(fim), Cinema = cinema, Produtor = produtor,
                AtoresFilmes = elenco.Select(a => new AtorFilme { Ator = a }).ToList()
            });
        }

        Filme("Órbita", "orbita", ECategoriaFilme.Ficcao,
            "Na última volta antes de retornar à Terra, uma astronauta capta um pedido de socorro com a própria voz.",
            32m, -3, 55, prisma, ana, clara, luiz);
        Filme("Maré Alta", "mare", ECategoriaFilme.Drama,
            "Duas irmãs voltam à vila onde cresceram para vender o barco da família. A maré lhes dá uma tarde para mudar de ideia.",
            24.5m, -6, 48, cais, davi, ines, clara);
        Filme("Desvio", "desvio", ECategoriaFilme.Suspense,
            "Um motorista aceita uma última corrida pela serra. A cada curva, o passageiro descreve o que vai acontecer no próximo quilômetro.",
            28m, -8, 40, luz, ana, lino, luiz);
        Filme("O Jardim Azul", "jardim", ECategoriaFilme.Animacao,
            "Uma pequena raposa encontra uma semente que só floresce à luz da lua e atravessa a floresta em busca de um lugar para plantá-la.",
            22m, -12, 35, prisma, bia, luiz, ines);
        Filme("Lado B", "lado-b", ECategoriaFilme.Comedia,
            "Dois músicos precisam reunir a banda para um show. O problema é que cada um lembra de um repertório diferente.",
            25m, 7, 67, luz, bia, lino, luiz);
        Filme("Pico Norte", "pico", ECategoriaFilme.Acao,
            "Ao ouvir um sinal de rádio no topo da montanha, uma guia refaz a rota de uma expedição desaparecida.",
            30m, 14, 75, prisma, ana, ines, lino);
        Filme("Sol de Junho", "sol", ECategoriaFilme.Documentario,
            "Três gerações de artesãos preparam os barcos que vão cruzar o rio na manhã da festa de São João.",
            20m, -55, -4, cais, davi, clara);
        Filme("Insônia", "insonia", ECategoriaFilme.Terror,
            "No apartamento em frente, uma janela se acende toda vez que Raul fecha os olhos.",
            28m, -60, -10, luz, bia, lino, clara);
        await db.SaveChangesAsync();
    }
}
