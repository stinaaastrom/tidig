# Backend

**OBS:** För att öppna den här markdown-filen på ett läsbart sätt: Högerklicka på filen i menyn och välj "Open Preview" .

## Komma igång

Först måste du skaffa **.NET 9.0**

Det skiljer sig på olika operativsystem
- följ [guiden på trs.samake.se](https://trs.samake.se/installation) för ditt operativsystem
- eller googla/chatgpt:a/Copilota hur du gör det på din dator

Testa att det funkar genom att köra: 
```sh
dotnet --version
```
Den borde då spotta ut: 
**9.0.201**

Och då vet vi att det funkar!

**När du har laddat ner .NET, kör kommandot nedan.** 
Den återställer projektets beroenden och verktyg som anges i csproj-filen. Detta är motsvarigt till `npm install` för frontend. 
```sh
dotnet restore
```


## Databas

**För att generera lokal databas.** (Applicera alla migrationer)
```sh
dotnet ef database update
```

### Läsa databas
För att enkelt kunna se allt i databasen rekommenderas att skaffa extensionen [**SQLite Viewer** till VSCode.](vscode://qwtel.sqlite-viewer)

---

### Nedan behövs bara om man ändrar och jobbar på backend!

Vid ändring av databas-struktur (Skapa ny migration)
```sh
dotnet ef migrations add <namn-på-migration>
dotnet ef database update
```

## Nu kommer vi till det roliga!
Om du följt instruktionerna ovan borde det bara vara att skriva 
```sh
dotnet run
# Alternativt:
dotnet run --login-bypass
```
för att starta upp backenden. Den kommer starta på porten **5142**.

### Skapa en ny uppgift:
```sh
curl -X POST http://localhost:5142/task -H "Content-Type: application/json" -d '{"Activity":"42069","Name":"Superkoolt uppdrag", "StartDate":"2025-03-15"}'
```
### Lägg till favorit:
```sh
curl -X POST http://localhost:5142/favourite -H "Content-Type: application/json" -d '{"TaskId":"0DCAD8C3-6840-49DF-BA78-DBC8CDBBF081"}'
```
### Lista alla uppgifter:
```sh
curl http://localhost:5142/tasks
```
### Hitta en särskild uppgift:
id kan bytas ut mot exempelvis 1
```sh
curl http://localhost:5142/tasks/{id}
```

### Se rapporterad tid för en användare, för varje månad, under ett specefikt år.
### year ska vara string, och taskid är valfritt att ha med. Med taskid får du tid för en specefik task
```sh
curl -X GET http://localhost:5142/times/{year}/{taskid?}
```

### Hitta alla users som är med i någon av /{taskid1},{taskid2}...
```sh
curl -G http://localhost:5142/members-of-tasks/"6583CC00-7E7A-4432-B5AE-A87B8F549665,4E75AF36-D332-41B6-AE2E-4EABF18F8E73"	
```

### Rapportvy: Utifrån en lista av userIds som indata, få en ReportView lista av rapporterad tid per månad, per uppgift utifrån angivet år. Byt ut till riktiga Idns och önskade år. 
```sh
curl "http://localhost:5142/report/users-task?userIds=1111-…&userIds=2222-…&year=2025"
```


### Raportvyn: Se users inrapporterade tid tifrån de tasks man skickar in
```sh
curl "http://localhost:5142/report/tasks-user?taskIds=1111-…&taskIds=2222-…&year=2024"
```

### Rapportvy: Utifrån en lista av userIds som indata, få en ReportView lista av rapporterad tid per månad, per uppgift utifrån angivet år. Byt ut till riktiga Idns och önskade år. 
```sh
curl "http://localhost:5142/report/users-task?userIds=1111-…&userIds=2222-…&year=2025"
```


### Raportvyn: Se users inrapporterade tid tifrån de tasks man skickar in
```sh
curl "http://localhost:5142/report/tasks-user?taskIds=1111-…&taskIds=2222-…&year=2024"
```

# Login-bypass

För att slippa LiU-SSO och kunna använda `curl`.

Navigera till `backend`.

Starta backend med loginbypass
```sh
dotnet run --login-bypass
```

Kör:
```sh
curl -c cookies.txt localhost:5142/auth?code=a
```

Nu har du en session, kakorna sparade i `./cookies.txt`

Du kan göra `curl`:s som vanligt nu, om du lägger til `-b cookies.txt`

```sh
curl -b cookies.txt localhost:5142/tasks
```


# `.env`

Nu krävs en `.env` för att prata med LiU SSO.

```sh
TenantId=913f18ec-7f26-4c5f-a816-784fe9a58edd
ClientId=0fccf093-0da9-4500-8489-a8dbf7b9cd4b
ClientSecret=... # fråga SamuelÅ/Axel
RedirectUri="http://localhost:5173/auth"

BypassLiuId=fakeuser # sätter både din LiuId OCH AccountId
BypassRole=Admin # eller User
```

Du kan alltså härma att du är en av personerna från `/seed`, genom att sätta `BypassLiuId` till någon av de låtsaspersonerna i seed-metoden.