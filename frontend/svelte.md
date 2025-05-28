# Svelte 5 Manual - Översikt

[Komplett dokumentation för Svelte](https://svelte.dev/docs/svelte/overview)

## Vad är Svelte?

Svelte är en komponent-baserad frontend-ramverk som kompilerar komponenter till optimerad vanilla JavaScript. Till skillnad från React eller Vue körs ingen runtime-kod i webbläsaren - Svelte "försvinner" under kompileringen och lämnar efter sig snabb JavaScript-kod.

Svelte har en väldigt bra tutorial som går att köra igenom på ca 1 timme: [Svelte Tutorial](https://svelte.dev/tutorial). Rekommenderas starkt för att lära sig grunderna i Svelte.

## [Svelte-filstruktur](https://svelte.dev/docs/svelte/svelte-files)

En Svelte-komponent består av upp till tre delar i en `.svelte`-fil:

```svelte
<script>
	// JavaScript/TypeScript logik
</script>

<!-- HTML markup med Svelte-syntax -->

<style>
	/* CSS som scopas till komponenten */
</style>
```

TypeScript stöds genom `<script lang="ts">` längst upp. Det finns två huvuddelar i en Svelte-komponent: **script-delen** (logik) och **HTML-delen** (markup med Svelte-syntax).

## \<script\>

Script-taggen innehåller komponentens logik och använder Svelte 5:s nya runes-system. Här defineras hur komponenten fungerar.

### [$state](https://svelte.dev/docs/svelte/$state)

Skapar reaktiv data som triggar uppdateringar när den ändras.

```javascript
let count = $state(0);
let user = $state({ name: 'Anna' });
```

### [$derived](https://svelte.dev/docs/svelte/$derived)

Skapar beräknade värden som uppdateras automatiskt när deras beroenden ändras. Uppdateras när något `$state` eller `$derived` värde som de beror på ändras.

```javascript
let doubled = $derived(count * 2);
let fullName = $derived.by(() => `${firstName} ${lastName}`);
```

### [$effect](https://svelte.dev/docs/svelte/$effect)

Kör sidoeffekter när reaktiva värden ändras. Kan returnera en cleanup-funktion.
Vi har använt `$effect` väldigt sparsamt då det är enkelt att skapa oönskade beroenden. Håll är till `$derived` och eventhantering så mycket som möjligt.

```javascript
$effect(() => {
	console.log(`Count är: ${count}`);
	return () => cleanup();
});
```

### [$props](https://svelte.dev/docs/svelte/$props)

Hanterar komponentens props på ett explicit sätt.

```javascript
let { title, count = 0 } = $props();
```

Vi har typat det som nedan:

```javascript
type Props = {
  title: string;
  count?: number;
};
let { title, count = 0 }: Props = $props();
```

### [$inspect](https://svelte.dev/docs/svelte/$inspect)

Debugging-verktyg som loggar värden när de ändras. Användbart under utveckling för att se hur data förändras. Kommer tas bort i produktion.

```javascript
$inspect(count);
$inspect('Debug:', user);
```

## HTML-delen

HTML-delen är exakt som vanlig HTML. Men `{variable}` kan användas för att använda värden definerade i `<script>`-delen. `{}` block kommer uppdateras om variabeln är en `$state` eller `$derived`.

Se [dokumentationen](https://svelte.dev/docs/svelte/basic-markup#Text-expressions)

### [Events](https://svelte.dev/docs/svelte/basic-markup#Events)

```svelte
<button onclick={handleClick}>Klicka här</button>

<button onclick={() => alert('Klickad!')}>Klicka här</button>
```

### [{#if}](https://svelte.dev/docs/svelte/if) - Villkorlig rendering

```svelte
{#if condition}
	<p>Sant</p>
{:else}
	<p>Falskt</p>
{/if}
```

### [{#each}](https://svelte.dev/docs/svelte/each) - Iteration

```svelte
{#each items as item (item.id)}
	<div>{item.name}</div>
{/each}
```

### [{#await}](https://svelte.dev/docs/svelte/await) - Hantera Promise

```svelte
{#await promise}
	<p>Laddar...</p>
{:then result}
	<p>{result}</p>
{:catch error}
	<p>Fel: {error}</p>
{/await}
```

### [Snippet](https://svelte.dev/docs/svelte/snippet) - Återanvändbara kodblock

```svelte
{#snippet cardTemplate(title)}
	<div class="card">{title}</div>
{/snippet}
```

### [render](https://svelte.dev/docs/svelte/@render) - Rendera snippets

```svelte
{@render cardTemplate('Min titel')}
```

### [bind:](https://svelte.dev/docs/svelte/bind)

Tvåvägsbinding mellan element och variabler.

```svelte
<input bind:value={name} />
<input type="checkbox" bind:checked={isActive} />
<select bind:value={selected}>...</select>
```

### [class](https://svelte.dev/docs/svelte/class)

Dynamiska CSS-klasser med Svelte 5:s nya syntax för conditionals i arrayer:

```svelte
<div class={['base-class', isLarge && 'scale-200', isActive && 'active']}>Innehåll</div>

<!-- Eller med template literals -->
<div class={`base-class ${isLarge ? 'scale-200' : ''} ${isActive ? 'active' : ''}`}>Innehåll</div>
```

Detta ersätter den gamla `class:active={isActive}` syntaxen och ger mer flexibilitet för villkorliga klasser.

## [\<style>](https://svelte.dev/docs/svelte/scoped-styles)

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
