# Backend

Först måste du skaffa dotnet 9.0
Det skiljer sig på olika operativsystem så googla/chatgpt:a hur du gör det på din dator
När du tror du lyckats kan du testa att köra: dotnet --version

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