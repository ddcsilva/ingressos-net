using System.Net;
using System.Text.RegularExpressions;
using IngressosNet.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace IngressosNet.Tests;

public sealed class AplicacaoTests : IDisposable
{
    private readonly string banco = Path.Combine(Path.GetTempPath(), $"ingressos-{Guid.NewGuid()}.db");
    private readonly WebApplicationFactory<Program> app;
    private readonly HttpClient cliente;

    public AplicacaoTests()
    {
        app = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
            host.UseSetting("ConnectionStrings:IngressosNetConnection", $"Data Source={banco};Pooling=False"));
        cliente = app.CreateClient();
    }

    public void Dispose()
    {
        cliente.Dispose();
        app.Dispose();
        File.Delete(banco);
    }

    private async Task<string> Pagina(string rota) => WebUtility.HtmlDecode(await cliente.GetStringAsync(rota));

    private async Task<HttpResponseMessage> Enviar(string origem, string destino, Dictionary<string, string> campos)
    {
        var html = await Pagina(origem);
        var token = Regex.Match(html, """name="__RequestVerificationToken"[^>]+value="([^"]+)""");
        Assert.True(token.Success);
        campos["__RequestVerificationToken"] = token.Groups[1].Value;
        return await cliente.PostAsync(destino, new FormUrlEncodedContent(campos));
    }

    [Fact]
    public async Task CatalogoDistinguePeriodosEBuscaSemAcentos()
    {
        var inicio = await Pagina("/");
        Assert.Contains("Órbita", inicio);
        Assert.DoesNotContain("Pico Norte", inicio);
        Assert.Contains("Pico Norte", await Pagina("/?filtro=breve"));
        Assert.Contains("Insônia", await Pagina("/?filtro=encerrados"));
        var busca = await Pagina("/?busca=ORBITA");
        Assert.Contains("Órbita", busca);
        Assert.DoesNotContain("Maré Alta", busca);
        Assert.Contains("Nenhum filme encontrado", await Pagina("/?busca=xyz"));
    }

    [Theory]
    [InlineData("Atores")]
    [InlineData("Cinemas")]
    [InlineData("Produtores")]
    public async Task CadastroPermiteCriarEditarERemoverSemDuplicar(string area)
    {
        var campos = new Dictionary<string, string> { ["Nome"] = "Cadastro inicial", ["Descricao"] = "Descrição" };
        var criado = await Enviar($"/{area}/Criar", $"/{area}/Criar", campos);
        criado.EnsureSuccessStatusCode();
        var id = criado.RequestMessage!.RequestUri!.Segments.Last();
        Assert.True(int.TryParse(id, out _));
        campos["Nome"] = "Cadastro alterado";
        var editar = $"/{area}/Editar/{id}";
        (await Enviar(editar, editar, campos)).EnsureSuccessStatusCode();
        Assert.Contains("Cadastro alterado", await Pagina($"/{area}/Detalhes/{id}"));
        Assert.DoesNotContain("Cadastro inicial", await Pagina($"/{area}"));

        var remover = $"/{area}/Remover/{id}";
        (await Enviar(remover, remover, [])).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync($"/{area}/Detalhes/{id}")).StatusCode);
    }

    [Fact]
    public async Task ImpedeRemocaoComFilmesVinculados()
    {
        var resposta = await Enviar("/Cinemas/Criar", "/Cinemas/Remover/1", []);
        Assert.Contains("filmes vinculados", await resposta.Content.ReadAsStringAsync());
        Assert.Contains("Filmes vinculados", await Pagina("/Cinemas/Detalhes/1"));
    }

    [Fact]
    public async Task AlteracaoSemTokenRetorna400()
    {
        var resposta = await cliente.PostAsync("/Atores/Remover/1", null);
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task CarrinhoRecalculaTotalPorSessaoELimpaAposSimulacao()
    {
        var inclusao = await Enviar("/Filmes/Detalhes/1", "/Carrinho/Alterar/1", new() { ["quantidade"] = "2" });
        inclusao.EnsureSuccessStatusCode();
        Assert.Contains("64,00", await Pagina("/Carrinho"));
        using var visitante = app.CreateClient();
        Assert.Contains("vazio", await visitante.GetStringAsync("/Carrinho"));
        var compra = await Enviar("/Carrinho", "/Carrinho/Finalizar", []);
        Assert.Contains("64,00", await compra.Content.ReadAsStringAsync());
        Assert.Contains("vazio", await Pagina("/Carrinho"));
    }

    [Theory]
    [InlineData(1, -1)]
    [InlineData(1, 11)]
    [InlineData(5, 1)]
    [InlineData(7, 1)]
    public async Task CarrinhoRecusaQuantidadeInvalidaOuFilmeForaDeCartaz(int id, int quantidade)
    {
        var resposta = await Enviar("/Filmes/Detalhes/1", $"/Carrinho/Alterar/{id}",
            new() { ["quantidade"] = quantidade.ToString() });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public void ExibicaoIncluiUltimoDiaInteiro()
    {
        var hoje = DateTime.Today;
        var filme = new Filme { DataDeLancamento = hoje, DataDeEncerramento = hoje };
        Assert.True(filme.EmCartaz(hoje.AddHours(23)));
        Assert.False(filme.EmCartaz(hoje.AddDays(1)));
    }

    [Fact]
    public async Task FilmeValidaDatasSalvaPrecoEAtualizaElenco()
    {
        var campos = new Dictionary<string, string>
        {
            ["Nome"] = "Filme de teste", ["Sinopse"] = "Um novo filme", ["Preco"] = "15,90",
            ["Inicio"] = "2030-04-10", ["Fim"] = "2030-04-01", ["CinemaId"] = "1",
            ["ProdutorId"] = "1", ["Elenco"] = "1", ["Categoria"] = "3"
        };
        const string criar = "/Filmes/Criar";
        var invalido = await Enviar(criar, criar, campos);
        Assert.Contains("O encerramento", await invalido.Content.ReadAsStringAsync());
        campos["Fim"] = "2030-04-30";
        var criado = await Enviar(criar, criar, campos);
        var detalhes = criado.RequestMessage!.RequestUri!.AbsolutePath;
        Assert.StartsWith("/Filmes/Detalhes/", detalhes);
        var html = await Pagina(detalhes);
        Assert.Contains("15,90", html);
        Assert.Contains("/Atores/Detalhes/1", html);

        var editar = detalhes.Replace("Detalhes", "Editar");
        campos["Elenco"] = "2";
        campos["Preco"] = "12.50";
        (await Enviar(editar, editar, campos)).EnsureSuccessStatusCode();
        html = await Pagina(detalhes);
        Assert.DoesNotContain("/Atores/Detalhes/1", html);
        Assert.Contains("/Atores/Detalhes/2", html);
        Assert.Contains("12,50", html);

        var remover = detalhes.Replace("Detalhes", "Remover");
        (await Enviar(remover, remover, [])).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync(detalhes)).StatusCode);
    }
}
