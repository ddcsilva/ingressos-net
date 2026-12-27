# IngressosNet

Catálogo de cinema em ASP.NET Core MVC. Você pode consultar a programação, explorar o elenco de um filme e simular a compra de ingressos. Os cadastros de filmes, cinemas, atores e produtores também podem ser editados pela interface.

![Programação do IngressosNet com quatro filmes em cartaz, cinemas e preços em reais](docs/programacao.jpg)

## Como executar

Instale o [SDK do .NET 10](https://dotnet.microsoft.com/pt-br/download/dotnet/10.0) e o Git. No terminal, execute os comandos abaixo.

```sh
git clone https://github.com/ddcsilva/IngressosNet.git
cd IngressosNet
dotnet run --project src/IngressosNet
```

Abra [localhost:5216](http://localhost:5216). Na primeira execução, o Entity Framework Core aplica as migrações e cria o arquivo SQLite `src/IngressosNet/ingressos.db` com oito filmes fictícios. As datas de exibição são calculadas a partir desse primeiro acesso. Os dados ficam salvos entre execuções.

## Experimente

1. Busque `orbita` para encontrar **Órbita**. A busca ignora diferenças de acentuação e de maiúsculas.
2. Abra o filme, consulte o elenco e adicione um ingresso ao carrinho. Aumente a quantidade para dois e confira o total de **R$ 64,00**.
3. Clique em **Simular compra**. A aplicação confirma o total e esvazia o carrinho da sessão.
4. Em **Novo filme**, escolha o cinema, a produção e o elenco. O período de exibição determina se o filme aparece em **Em cartaz**, **Em breve** ou **Encerrados**.

Esta é uma demonstração local com cadastros abertos, sem autenticação, pagamento ou reserva de assentos. O carrinho fica na memória do servidor e expira com a sessão. Nenhum ingresso real é emitido.

## Decisões de implementação

- **ASP.NET Core MVC e Razor** renderizam as páginas em português. Os formulários usam validação no servidor e proteção antifalsificação.
- **Entity Framework Core e SQLite** mantêm os relacionamentos entre filmes, cinemas e produtores. A tabela de associação `AtoresFilmes` permite que cada ator participe de vários filmes. Para remover um cadastro vinculado, primeiro altere os filmes correspondentes.
- **Carrinho por sessão** com limite de dez ingressos por filme. O servidor consulta os preços e confere a disponibilidade antes de concluir a simulação.

## Testes

Na raiz do repositório, execute a suíte com xUnit.

```sh
dotnet test src/IngressosNet.sln
```

Os [testes de integração](src/IngressosNet.Tests/AplicacaoTests.cs) iniciam a aplicação com `WebApplicationFactory` e bancos SQLite temporários. Eles cobrem filtros, busca, cadastros, vínculos, validação de datas, proteção dos formulários e isolamento do carrinho por sessão.

## Origem

Projeto de estudo de [Danilo Silva](https://www.linkedin.com/in/ddcsilva/) iniciado em junho de 2024, baseado no [eTickets](https://github.com/etrupja/complete-ecommerce-aspnet-mvc-application), do curso [ASP.NET Core MVC | Build a Complete eCommerce App](https://www.udemy.com/course/complete-ecommerce-aspnet-mvc-application/) de Ervis Trupja.

A [versão de 2024](https://github.com/ddcsilva/IngressosNet/tree/73b3bef) usava .NET 8 e SQL Server LocalDB. A revisão para portfólio atualizou a aplicação para .NET 10 e SQLite, completou os cadastros e acrescentou a simulação de compra, os cartazes em SVG e os testes automatizados.

As fontes [DM Sans](src/IngressosNet/wwwroot/fonts/DM-Sans-LICENSE.txt) e [Barlow Condensed](src/IngressosNet/wwwroot/fonts/Barlow-LICENSE.txt) acompanham o projeto com suas licenças.
