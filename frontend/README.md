# Frontend

För installation och körning av frontend, se [README.md](../README.md).
(klicka på länkarna för att gå till respektive dokumentation)

## Innehållsförteckning

- [Generell information](#generell-information)
- [Automatisk generering av API-klient](#automatisk-generering-av-api-klient)
  - [Använding av typer](#anvandsning-av-typer)
- [Innan commit](#innan-commit)
- [Styling](#styling)
- [SvelteKit](#sveltekit)
  - [Routing](#routing)
  - [Datahämtning](#datahamtning)
  - [Query-parametrar](#query-parametrar)
  - [Form-hantering](#form-hantering)

## <a id="generell-information"></a>Generell information

Projektet är byggt med [Svelte 5](https://svelte.dev/docs/svelte/overview) (se [svelte.md](./svelte.md) för en översiktlig bild om Svelte) och [SvelteKit](https://svelte.dev/docs/kit/introduction). All kod är typad med TypeScript. Styling är gjort med [TailwindCSS](https://tailwindcss.com/) och [DaisyUI](https://daisyui.com/) för färdiga komponenter. Kopplingen mot backend görs med [Zodios](https://www.zodios.org/) vars API är autogenererat från OpenAPI-specifikationer med [openapi-zod-client](https://github.com/astahmer/openapi-zod-client).

## <a id="automatisk-generering-av-api-klient"></a>Automatisk generering av API-klient

Vid ändring i backend måste API-klienten genereras om. Detta görs i terminalen med kommandot som startar backend och hämtar den senaste OpenAPI-specifikationen:

```bash
npm run autogenerate:types
```

Efter uppdatering av API-klienten, kolla så att inga fel har uppstått med

```bash
npm run check
```

Som kollar att ingen sida gick sönder efter uppdateringen.

### <a id="anvandsning-av-typer"></a>Använding av typer

API-klienten genererar automatiska funktioner för att hämta data från backend. Det går även att använda typerna direkt i komponenter, e.g. för att typa vad komponenten tar emot som props.

Exempelvis `TaskCard.svelte`:

```javascript
<script lang="ts">
	import type { TaskView } from '$lib/api';

	type Props = {
		task: TaskView;
	};
	let { task }: Props = $props();
</script>
<h1>{task.name}</h1>
```

## <a id="innan-commit"></a>Innan commit

Innan du commitar, kör följande kommandon för att säkerställa att koden är korrekt formatterad och typad:

```bash
npm run format
npm run check
npm run lint
```

## <a id="styling"></a>Styling

TailwindCSS används för styling. Det innebär att klasser läggs direkt i HTML-elementen.

```html
<div class="rounded bg-blue-500 p-4 text-white">Detta är en blå ruta med vit text.</div>
```

DaisyUI används för att ge färdiga komponenter som knappar, formulär och modaler. Se [DaisyUI-dokumentationen](https://daisyui.com/docs/use/) för mer information. Vid utökning, kolla alltid om det finns en färdig komponent i DaisyUI innan du skapar en egen.

## <a id="sveltekit"></a>[SvelteKit](https://svelte.dev/docs/kit/introduction)

SvelteKit är ett ramverk för att bygga Svelte-applikationer. Varje sida är skriven i Svelte språket och Sveltekit är det som kopplar ihop flera av dessa sidor och hanterar datahämtning. Alla filer som börjar med `+` är speciella för SvelteKit och har en särskild funktionalitet. Se [här](https://svelte.dev/docs/kit/routing) för lista över alla speciella filer.

### <a id="routing"></a>[Routing](https://svelte.dev/docs/kit/routing)

Sökvägar definieras i `src/routes`. Varje `+page.svelte`-fil representerar en faktiskt sida. Exempelvis `src/routes/tasks/+page.svelte` är den filen som renderas när användaren navigerar till `/tasks`.

Sökvägar kan ha parametrar, exempelvis `src/routes/tasks/[taskId]/+page.svelte` matchar URL:en `/tasks/123` där `taskId` är `123`.

### <a id="datahamtning"></a>[Datahämtning](https://svelte.dev/docs/kit/load)

Vid nästan alla sökvägar finns en `+page.server.ts`-fil som hämtar data från backend. Den definerar en `load`-funktion som körs på servern innan sidan renderas. Datan som returnerars från `load`-funktionen blir tillgängligt i `+page.svelte` i `$props` som `data` och är automatiskt typat.

I `+page.server.ts` står:

```javascript
export const load = async ({ locals, url }) => {
	const task = await locals.client.Task_GetTask({
		params: {
			id: params.taskId
		}
	});
	return { task: task };
};
```

Det blir tillgängligt i sidan `+page.svelte` i samma mapp:

```javascript
<script lang="ts">
	const { data } = $props(); //Automatiskt typat att data.task är en Task
	console.log(data.task.id)
</script>
<h1>{data.task.name}</h1>
```

### <a id="query-parametrar"></a>Query-parametrar

I en `load`-funktion kan query-parametrar hämtas och ändra vad som hämtas från backend. Genom att skapa länkar som sätter query-parametrar kan användaren filtrera eller sortera data. När en länk med query-parametrar klickas, kommer `load`-funktionen att köras igen med de nya parametrarna.

I komponenten kan du skapa länkar med query-parametrar:

```svelte
<script lang="ts">
	import { getNumberParam, getParam, setParam } from '$lib/params';

	// getParam funktioner uppdateras automatiskt när query-parametrar ändras om $derived används
	let page = $derived(getNumberParam('page', 1));
	let name = $derived(getParam('name', 'okändPerson'));
</script>

<h1>Person: {name}. Sida: {page}</h1>

<a href="?page=1">Gå till sida 1</a>
<a href={setParam('page', page - 1)}>Förra sida</a>
```

`setParam` är en funktion som skapar en ny URL med den angivna query-parametern. Alla andra query-parametrar bevaras. Mer info finns i `src/lib/params.ts`.

I `+page.server.ts` kan query-parametrar hämtas från `url.searchParams`:

```javascript
export async function load({ url, locals }) {
	const page = Number(url.searchParams.get('page')) || 10;
	const tasks = await locals.client.Task_GetTasks({ query: { page } });
	return { tasks };
}
```

### <a id="form-hantering"></a>[Form-hantering](https://svelte.dev/docs/kit/form-actions)

I SvelteKit är det standard att använda `<form>`-element för att skicka data till servern. Se mer information i [SvelteKit Forms](https://svelte.dev/docs/kit/form-actions). Vi har även använt ett bibliotek som heter [Superforms](https://superforms.rocks/) för att hantera formulär på ett typsäkert sätt.
