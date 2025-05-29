# Svelte 5 Manual - Översikt

(klicka på länkarna för att gå till respektive dokumentation)

[Komplett dokumentation för Svelte](https://svelte.dev/docs/svelte/overview)

# Innehållsförteckning

- [Vad är Svelte?](#vad-ar-svelte)
- [Svelte-filstruktur](#svelte-filstruktur)
- [\<script>](#script)
  - [\$state](#state)
  - [\$derived](#derived)
  - [\$effect](#effect)
  - [\$props](#props)
  - [\$inspect](#inspect)
  - [Stores](#stores)
- [HTML-delen](#html-delen)
  - [Text-uttryck](#text-uttryck)
  - [Events](#events)
  - [{#if} - Villkorlig rendering](#if-villkorlig-rendering)
  - [{#each} - Iteration](#each-iteration)
  - [{#await} - Hantera Promise](#await-hantera-promise)
  - [Snippet - Återanvändbara kodblock](#snippet-ateranvandbara-kodblock)
  - [render - Rendera snippets](#render-rendera-snippets)
  - [bind:](#bind)
  - [class](#class)
- [\<style>](#style)

## <a id="vad-ar-svelte"></a>Vad är Svelte?

Svelte är en komponent-baserad frontend-ramverk som kompilerar komponenter till optimerad vanilla JavaScript. Till skillnad från React eller Vue körs ingen runtime-kod i webbläsaren - Svelte "försvinner" under kompileringen och lämnar efter sig snabb JavaScript-kod.

Svelte har en väldigt bra tutorial som går att köra igenom på ca 1 timme: [Svelte Tutorial](https://svelte.dev/tutorial). Rekommenderas starkt för att lära sig grunderna i Svelte.

## <a id="svelte-filstruktur"></a>[Svelte-filstruktur](https://svelte.dev/docs/svelte/svelte-files)

En Svelte-komponent består av upp till tre delar i en `.svelte`-fil:

```svelte
<script lang="ts">
	// JavaScript/TypeScript logik
</script>

<!-- HTML markup med Svelte-syntax -->

<style>
	/* CSS som scopas till komponenten */
</style>
```

TypeScript stöds genom `<script lang="ts">` längst upp.

Praxis är att `.svelte`-filer börjar med en stor bokstav, exempelvis `MyComponent.svelte`. För att kunna skilja det från HTML-element.

Det finns två huvuddelar i en Svelte-komponent: **script-delen** (logik) och **HTML-delen** (markup med Svelte-syntax).

## <a id="script"></a>\<script\>

Script-taggen innehåller komponentens logik och det Svelte lägger till är speciella funktioner som kallas [runes](https://svelte.dev/docs/svelte/what-are-runes). De är `$state`, `$derived`, `$effect`, `$props` och `$inspect`.

### <a id="state"></a>[\$state](https://svelte.dev/docs/svelte/$state)

Skapar reaktiv data som triggar uppdateringar när den ändras.

Motsvarar `useState` i React

```javascript
<script lang="ts">
	let count = $state(0);
	let user = $state({ name: 'Anna', age: 30 });
</script>
```

### <a id="derived"></a>[\$derived](https://svelte.dev/docs/svelte/$derived)

Skapar beräknade värden som uppdateras automatiskt när deras beroenden ändras. Uppdateras när något `$state` eller `$derived` värde som de beror på ändras.

```javascript
<script lang="ts">
	let doubled = $derived(count * 2); let fullName = $derived.by(() => `${user.name} - ${user.age}`);
</script>
```

### <a id="effect"></a>[\$effect](https://svelte.dev/docs/svelte/$effect)

Kör sidoeffekter när reaktiva värden ändras. Kan returnera en cleanup-funktion.
Vi har använt `$effect` väldigt sparsamt då det är enkelt att skapa oönskade beroenden. Håll är till `$derived` och eventhantering så mycket som möjligt.

Motsvarar `useEffect` i React,

```javascript
<script lang="ts">
	// Kommer att skapa en ny tick funktion när `tickInterval` ändras (om den är en $state eller $derived)
	$effect(() => {
		let timer = setTimeout(() => {
			console.log(`Tick`);
		}, tickInterval);
		return () => clearTimeout(timer);
	});
</script>
```

### <a id="props"></a>[\$props](https://svelte.dev/docs/svelte/$props)

Hanterar komponentens props på ett explicit sätt.

`Child.svelte`

```javascript
<script>
	let { title, count = 0 } = $props();
</script>
<p>{title}: {count}</p>
```

`Parent.svelte`

```svelte
<script>
	import Child from './Child.svelte';
</script>

<Child title="Timer" count={5} />
```

Vi har typat det som nedan:

```javascript
<script lang="ts">
	type Props = {
	title: string;
	count?: number;
	};
	let { title, count = 0 }: Props = $props();
</script>
```

### <a id="inspect"></a>[\$inspect](https://svelte.dev/docs/svelte/$inspect)

Debugging-verktyg som loggar värden när de ändras. Användbart under utveckling för att se hur data förändras. Kommer tas bort i produktion.

```javascript
<script lang="ts">
	let age = $state(0);
	let user = $derived({ name: 'Anna', age });
	$inspect(count);
	$inspect('Debug:', user);
</script>
```

### <a id="stores"></a>[Stores](https://svelte.dev/docs/svelte/stores)

I tidigare versioner av Svelte användes sk "stores" för att hantera delad state mellan komponenter. Det förekommer i vissa äldre bibliotek och finns på några ställen i vår kodbas. Om du ser något som `$form` är `form` en storevariabel och `$form` är sättet man läser värdet från den.

## <a id="html-delen"></a>HTML-delen

HTML-delen är som vanlig HTML med utökning av en template syntax.

### <a id="text-uttryck"></a>[Text-uttryck](https://svelte.dev/docs/svelte/basic-markup#Text-expressions)

För att använda värden definerade i `<script>`-delen kan du använda `{}` block. Dessa block kommer uppdateras om variabeln är en `$state` eller `$derived`. Kan innehålla JavaScript-uttryck.

```svelte
<p>Värde: {count}</p><p class="text-red {textClasses}">Sin: {Math.sin(count) + Math.PI}!</p>
```

### <a id="events"></a>[Events](https://svelte.dev/docs/svelte/basic-markup#Events)

```svelte
<button onclick={handleClick}>Klicka här</button>

<button onclick={() => alert('Klickad!')}>Klicka här</button>
```

### <a id="if-villkorlig-rendering"></a>[{#if}](https://svelte.dev/docs/svelte/if) - Villkorlig rendering

```svelte
{#if condition}
	<p>Sant</p>
{:else}
	<p>Falskt</p>
{/if}
```

### <a id="each-iteration"></a>[{#each}](https://svelte.dev/docs/svelte/each) - Iteration

```svelte
{#each items as item (item.id)}
	<div>{item.name}</div>
{/each}
```

### <a id="await-hantera-promise"></a>[{#await}](https://svelte.dev/docs/svelte/await) - Hantera Promise

```svelte
{#await promise}
	<p>Laddar...</p>
{:then result}
	<p>{result}</p>
{:catch error}
	<p>Fel: {error}</p>
{/await}
```

### <a id="snippet-ateranvandbara-kodblock"></a>[Snippet](https://svelte.dev/docs/svelte/snippet) - Återanvändbara kodblock

```svelte
{#snippet cardTemplate(title)}
	<div class="card">{title}</div>
{/snippet}
```

### <a id="render-rendera-snippets"></a>[render](https://svelte.dev/docs/svelte/@render) - Rendera snippets

```svelte
{@render cardTemplate('Min titel')}
```

### <a id="bind"></a>[bind:](https://svelte.dev/docs/svelte/bind)

Tvåvägsbinding mellan element och variabler.

```svelte
<input bind:value={name} />
<input type="checkbox" bind:checked={isActive} />
<select bind:value={selected}>...</select>
```

Går även att binda till element med [`bind:this={variable}`](https://svelte.dev/docs/svelte/bind#bind:this) för att få referenser till DOM-element.

### <a id="class"></a>[class](https://svelte.dev/docs/svelte/class)

Dynamiska CSS-klasser med Svelte 5:s nya syntax för conditionals i arrayer:

```svelte
<div class={['base-class', isLarge && 'scale-200', isActive && 'active']}>Innehåll</div>

<!-- Eller med template literals -->
<div class={`base-class ${isLarge ? 'scale-200' : ''} ${isActive ? 'active' : ''}`}>Innehåll</div>
```

Detta ersätter den gamla `class:active={isActive}` syntaxen och ger mer flexibilitet för villkorliga klasser.

## <a id="style"></a>[\<style>](https://svelte.dev/docs/svelte/scoped-styles)

CSS som automatiskt scopas till komponenten. Kan också använda `:global()` för globala styles.

```svelte
<style>
	.my-class {
		color: blue;
	}
	:global(.global-class) {
		font-size: 16px;
	}
</style>
```
