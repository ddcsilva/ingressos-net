# IngressosNet

![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core%20MVC-57606A?style=flat)
![.NET 10](https://img.shields.io/badge/.NET%2010-57606A?style=flat)
![SQLite](https://img.shields.io/badge/SQLite-57606A?style=flat)

Browse a cinema schedule, look up a film’s cast, and simulate buying tickets. You can also edit the catalog and see how changing a film’s screening dates affects its availability.

[Getting started](#getting-started) · [Try the demo](#usage) · [Tests](#tests)

![The IngressosNet schedule shows four films now playing, with posters, genres, cinemas, and ticket prices in Brazilian reais.](docs/programacao.jpg)

## Features

- Search by title regardless of case or accents. Filter films by **Em cartaz** (now playing), **Em breve** (coming soon), or **Encerrados** (past screenings).
- Create, edit, and remove films, cinemas, actors, and producers. Follow links from a film to its cast and from an actor to their films.
- Add up to ten tickets per film to the cart and review the total before simulating checkout.

## Tech stack

| Component | Technology | Role |
| --- | --- | --- |
| Web application | ASP.NET Core MVC and Razor on .NET 10 | Render the Portuguese interface, validate forms on the server, and verify antiforgery tokens. |
| Catalog | Entity Framework Core and SQLite | Store films and their relationships, apply migrations, and load sample data. |
| Tests | xUnit and WebApplicationFactory | Exercise the application against temporary SQLite databases. |

## Getting started

Install Git and the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Run these commands in a terminal.

```sh
git clone https://github.com/ddcsilva/IngressosNet.git
cd IngressosNet
dotnet run --project src/IngressosNet
```

Open [localhost:5216](http://localhost:5216). On first launch, EF Core creates `src/IngressosNet/ingressos.db` and loads eight fictional films. Four appear under **Em cartaz**. The app sets screening dates relative to that first launch and saves catalog changes between runs.

**Local demo only.** Anyone who can access the app can edit the catalog without signing in. Checkout never charges a payment method, reserves a seat, or issues a ticket.

## Usage

On a fresh database, try buying two tickets for **Órbita**.

1. Enter `orbita` in **Buscar filme** and press Enter. Open **Órbita** to see the cast and cinema.
2. Select **Adicionar ao carrinho**. In the cart, press **+** once. Two tickets at **R$ 32,00** each bring the total to **R$ 64,00**.
3. Select **Simular compra**. The app confirms the total and clears your cart.

To try scheduling a film, select **Novo filme**. Choose a cinema, producer, and cast, then set the opening date to tomorrow and the closing date to a later day. Save the film and look for it under **Em breve**.

## Technical decisions

**Recheck prices and availability at checkout.** The [cart](src/IngressosNet/Services/Carrinho.cs) keeps film IDs and quantities in server memory for each session. A film’s price or screening window can change while it sits in a cart. Before confirming the total, the server reads current prices from SQLite and drops films that are no longer playing. The cart expires with the session.

**Keep film credits consistent.** The `AtoresFilmes` table links actors and films so each actor can appear in multiple productions. To delete an actor, cinema, or producer, first edit the films that reference that record.

## Tests

Run the suite from the repository root.

```sh
dotnet test src/IngressosNet.sln
```

The [test suite](src/IngressosNet.Tests/AplicacaoTests.cs) covers search and filters, catalog edits, linked records, screening dates, form protection, cart isolation, and checkout. Each integration test uses a temporary database so it leaves the local catalog untouched.

## Origin and credits

[Danilo Silva](https://www.linkedin.com/in/ddcsilva/) started IngressosNet in June 2024 as a study project based on [eTickets](https://github.com/etrupja/complete-ecommerce-aspnet-mvc-application) from Ervis Trupja’s course [ASP.NET Core MVC | Build a Complete eCommerce App](https://www.udemy.com/course/complete-ecommerce-aspnet-mvc-application/).

The [2024 version](https://github.com/ddcsilva/IngressosNet/tree/73b3bef65f338f2b85175c91ff7b8ce34cc19819) used .NET 8 and SQL Server LocalDB. The [portfolio revision](https://github.com/ddcsilva/IngressosNet/commit/c0d94575531b08c31a2e55a00234174741752fdf) moved the app to .NET 10 and SQLite, completed catalog management, and added simulated checkout, SVG posters, and automated tests.

The bundled fonts include their license files for [DM Sans](src/IngressosNet/wwwroot/fonts/DM-Sans-LICENSE.txt) and [Barlow Condensed](src/IngressosNet/wwwroot/fonts/Barlow-LICENSE.txt).
