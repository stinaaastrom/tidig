# Frontend

OBS: För att öppna den här markdown-filen på ett läsbart sätt: Högerklicka på filen i menyn och välj "Open Preview".

## Komma igång

### 1. Hämta senaste commit från main

Se till att du är på main branchen och hämta senaste committen:

```sh
git checkout main
git pull origin main
```

### 1. Installera Node.js

För att köra frontend måste du först installera Node.js.

- Ladda ner och installera Node.js (https://nodejs.org/en).

Testa att installationen lyckades genom att köra:

```sh
node --version
npm --version
```

### 2. Installera projektets beroenden

Navigera till frontend-mappen och kör följande kommando för att installera alla beroenden:

```sh
npm install
```

### 3. Environment-fil (.env)

Skapa en .env-fil i rotkatalogen för frontend med följande innehåll:

```sh
DATABASE_URL="postgres://admin:t389bt6uFkkhtH@pg.jakobtor.casa:5432/sara_dev?sslmode=disable"
BACKEND_URL="http://localhost:5142"
```

### 4. Starta frontend

När alla steg ovan är klara, kör följande kommando för att starta frontend:

```sh
npm run dev
```

## Bekräfta koppling till backend

Se till att backend kör på port 5142 enligt backend-instruktionerna. Nu kan du öppna din frontend i webbläsaren och kontrollera att allt fungerar.

## För att generera om fronends api schema:

```sh
npm run autogenerate:types
```
