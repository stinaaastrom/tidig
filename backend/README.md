# Backend

Börja med denna.  Den återställer projektets beroenden och verktyg som anges i csproj-filen.
```sh
dotnet restore
```

För att generera lokal databas. (Applicera alla migrationer)
```sh
dotnet ef database update
```

Vid ändring av databas-struktur:
```sh
dotnet ef migrations add {namn på nya tablet}
dotnet ef database update
```