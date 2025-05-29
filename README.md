<div align="center">
    <h1>
        <img src="./frontend/static/favicon.svg">
        TIDIG
    </h1>
    <em>TIdsredovisning för DIGitaliseringsavdelningen</em>
</div>

## Innehåll

- [Installation](#installation)
- [Utveckling](#utveckling)
  - [Backend](#backend)
  - [Frontend](#frontend)
- [Driftsättning](#driftsättning)
  - [Backend](#backend)
  - [Frontend](#frontend)
  - [Miljövariabler](#miljövariabler)
  - [Docker](#docker)
- [Struktur](#struktur)
  - [Frontend](#frontend-2)
  - [Backend](#backend-2)
  - [Databas](#databas)
- [API-dokumentation](#api-dokumentation)
- [Testning](#testning)

## Installation
Du behöver installera

- .NET 9
- Node (endast testat på >=24)
- npm (endast testat på >=10)

### Backend
1. Navigera in i `backend/`
2. Installera paket
```sh
    dotnet tool restore
    dotnet ef database update
```
Se till .env-fil är ifylld, se [Miljövariabler](#miljovariabler) nedan.

### Frontend
1. Navigera in i `frontend/`
2. Installera paket
```sh
    npm install
    npm run dev
```
Se till .env-fil är ifylld, se [Miljövariabler](#miljovariabler) nedan.


## Utveckling
Vid ändringar i koden bör testning och lintning göras innan commit.
### Backend
```sh
cd backend/
dotnet build
dotnet csharpier .

cd Tests/
dotnet tool restore # behövs endast första gången
dotnet test
```
Om rutter eller modellar har ändrats, kör även testerna för frontend. Se nedan.

### Frontend
```sh
cd frontend/

npm run autogenerate:types # om backend har ändrats
npm run format
npm run lint
npm run check
```

## Driftsättning

### Backend
1. Navigera in i `backend/`

2. Bygg
    ```sh
    dotnet publish
    ```
    Nu finns `backend/bin/Release/net9.0/publish/backend`

3. För att servera backend i produktion, kör binären
    ```sh
    backend/bin/Release/net9.0/publish/backend
    ```

### Frontend

1. Navigera in i `frontend/`

2.  Bygg
    ```sh
    npm run build
    ```

    Nu finns `frontend/build/`. Här är den färdigbyggda miljön. För att servera, kör

3. För att servera frontend i produktion:
    ```sh
    node build/
    ```

### Miljövariabler
För att köra programmet krävs vissa miljövariabler. 

För backend behövs följande:
```sh
# Fås från Entra ID applikationen
TenantId=xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
ClientId=xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
ClientSecret=xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
RedirectUri=https://trs.liu.se/auth # eller http://localhost:5173/auth vid lokal utveckling

# Behövs endast vid utveckling för att kringå autentisering via LIU-SSO
BypassLiuId=fakeuser # sätter både din LiuId OCH AccountId
BypassRole=Admin # eller User
```
För frontend behövs följande:
```sh
BACKEND_URL=http://localhost:5142 # eller http://backend:5142 vid docker nätverk
```

### Docker

> Om man använder Docker behövs inga paket installeras, och allt bygg för produktion sker när image:n skapas.

I roten av repo:t finns en `docker-compose.yaml`, och i `backend/` och `frontend/` finns respektive Dockerfile:s.

För att sätta miljövariabler i containrarna kan `docker-compose.yaml` i kombination med en `.env`-fil användas för hemligheter. Alternativt kan [Docker secrets](https://docs.docker.com/compose/how-tos/use-secrets/) användas, men det har inte vidare undersökts.


## Struktur

![](./media/blockschema.png)

### Frontend
Är skapad i Javascriptramverket [Svelte](https://svelte.dev/docs/svelte/).

```sh
.
├── package.json        # npm-paket
├── src
│   ├── app.css         # global CSS
│   ├── app.d.ts        # typdefinitioner för Svelte
│   ├── app.html        
│   ├── hooks.server.ts # server-side hooks, körs innan varje request. Hanterar bla auth
│   ├── hooks.ts        # client side hooks, hanterar kodning och avkodning av icke POJO 
│   ├── lib             # innehåller komponenter, verktyg, konstanter och typer
│   └── routes          # alla sökvägar på frontenden
├── static              # exempelvis bilder, fonts
├── svelte.config.js    # konfiguration för Svelte
├── tsconfig.json
└── vite.config.ts
```

### Backend
Är skapad i .NET med [ASP.NET Core](https://github.com/dotnet/aspnetcore) och [EF Core](https://github.com/dotnet/efcore).

```sh
.
├── appsettings.Development.json
├── appsettings.json
├── backend.csproj
├── backend.http
├── backend.sln
├── Properties
│   └── launchSettings.json
├── src
│   ├── Controllers # ändpunkter
│   ├── Converters # utilitetsfunktioner
│   ├── Models # databasmodeller (EFCore)
│   ├── Program.cs
│   └── Services # långlivade tjänster
└── Tests
    ├── azure-pipelines.yml
    ├── backend.Tests.csproj
    ├── coverage
    └── src # här skrivs tests
```

### Databas
Genereras från modeller i C\#-koden.

![](./media/databasdiagram.png)

## API-dokumentation
När backenden körs i utvecklingsläge (med `dotnet run`), serveras en dokumentation över ändpunkterna på http://localhost:5142/redoc. Dokumentationen genereras automatiskt från ändpunktsmetodernas signatur och kommentarer.

## Testning
Mycket av backendkoden testas med `xUnit`. För att köra testerna, navigera till `backend/Tests/` och kör

```sh
dotnet tool restore # behövs endast första gången
dotnet test
```

Det kommer genereras en HTML-rapport med hjälp av [ReportGenerator](https://github.com/danielpalme/ReportGenerator), den senaste rapporten hamnar alltid i `backend/Tests/coverage/`. För att enkelt servera rapporten på `localhost` kan man köra

```sh
dotnet serve
```


