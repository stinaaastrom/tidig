# Backend

Först måste du skaffa .NET 9.0

Det skiljer sig på olika operativsystem
- följ [guiden på trs.samak.se](https://trs.samake.se/installation) för ditt operativsystem
- så googla/chatgpt:a hur du gör det på din dator

**Börja med denna.** Den återställer projektets beroenden och verktyg som anges i csproj-filen. Detta är motsvarigt till `npm install`
```sh
dotnet restore
```

För att generera lokal databas. (Applicera alla migrationer)
```sh
dotnet ef database update
```

---

Nedan behövs bara om man ändrar och jobbar på backend!

Vid ändring av databas-struktur (Skapa ny migration)
```sh
dotnet ef migrations add <namn-på-migration>
dotnet ef database update
```
