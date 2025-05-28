# Frontend

## Generell information

Projektet är byggt med [Svelte 5](https://svelte.dev/docs/svelte/overview) (se [svelte.md](./svelte.md) för en översiktlig bild om Svelte) och [SvelteKit](https://svelte.dev/docs/kit/introduction). Allt är byggt med TypeScript för typsäkerhet. Styling är gjort med [TailwindCSS](https://tailwindcss.com/) och [DaisyUI](https://daisyui.com/) för färdiga komponenter. Kopplingen mot backend görs med [Zodios](https://www.zodios.org/) vars API är autogenererat från OpenAPI-specifikationer med [openapi-zod-client](https://github.com/astahmer/openapi-zod-client).

## [SvelteKit](https://svelte.dev/docs/kit/introduction)

SvelteKit är ett ramverk för att bygga Svelte-applikationer. Den hanterar routing och hämtning av data från backend.

### Routing

Sökvägar definieras i `src/routes`. Varje `+page.svelte`-fil representerar en faktiskt sida. Exempelvis `src/routes/tasks/+page.svelte` är den filen som renderas när användaren navigerar till `/tasks`.

Sökvägar kan ha parametrar, exempelvis `src/routes/tasks/[taskId]/+page.svelte` matchar URL:en `/tasks/123` där `taskId` är `123`.

### Datahämtning

Vid nästan alla sökvägar finns en `+page.server.ts`-fil som hämtar data från backend. Den definerar en `load`-funktion som körs på servern innan sidan renderas. Datan som returnerars från `load`-funktionen blir tillgängligt i komponenten i `$props` som `data` och är automatiskt typat.

I `+page.server.ts` står:

```javascript
export async function load({ params, locals }) {
	const task = await locals.client.Task_GetTask({
		params: {
			id: params.taskId
		}
	});
	return { task };
}
```

Det blir tillgängligt i komponenten:

```javascript
<script lang="ts">
	const {data} = $props(); //Automatiskt typat att data.task är en Task console.log(data.task.id)
</script>
```

### Query-parametrar

I en `load`-funktion kan query-parametrar hämtas och ändra vad som hämtas från backend. Genom att skapa länkar som sätter query-parametrar kan användaren filtrera eller sortera data. När en länk med query-parametrar klickas, kommer `load`-funktionen att köras igen med de nya parametrarna.

I komponenten kan du skapa länkar med query-parametrar:

```svelte
<a href="?page=2">Gå till sida 2</a>

<a href={setParam('page', page - 1)}>Sortera stigande</a>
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

### Form-hantering

I SvelteKit är det standard att använda `<form>`-element för att skicka data till servern. Se mer information i [SvelteKit Forms](https://svelte.dev/docs/kit/form-actions). Vi har även använt ett bibliotek som heter [Superforms](https://superforms.rocks/) för att hantera formulär på ett typsäkert sätt.
