<script lang="ts">
	import { List, MagnifyingGlass, X } from 'phosphor-svelte';
	import { page } from '$app/state';
	import { onNavigate } from '$app/navigation';
	import type { Theme } from '$lib/types';

	type Props = {
		theme: Theme;
	};

	let { theme = 'default' }: Props = $props();

	let open = $state(false);

	onNavigate(() => {
		open = false;
	});

	const buttons = [
		{ name: 'Tidsredovisning', link: '/' },
		{ name: 'Uppgifter', link: '/tasks' },
		{ name: 'Rapporter', link: '/reports' },
		{ name: 'Statistik', link: '/statistics' }
	];

	// To avoid flickering on page load, a theme cookie is set
	// the backend will read this cookie and set the theme accordingly
	// before the page is rendered
	const saveThemePreference = (theme: Theme) => {
		const oneYearFromNow = new Date();
		oneYearFromNow.setFullYear(oneYearFromNow.getFullYear() + 1);

		document.cookie = `theme=${theme}; expires=${oneYearFromNow.toUTCString()}; path=/`;
	};
</script>

<div
	class="bg-neutral text-neutral-content relative flex items-center justify-between px-2 sm:justify-around"
>
	<div class="flex gap-4 sm:hidden">
		<button
			onclick={() => {
				open = !open;
			}}
			class="cursor-pointer"
		>
			{#if open === true}
				<X size="36" />
			{:else}
				<List size="36" />
			{/if}
		</button>
		<MagnifyingGlass size="36" />
	</div>
	<div class="hidden h-full sm:flex">
		{#each buttons as item (item.name)}
			<a
				href={item.link}
				class="btn btn-neutral focus-visible:outline-primary h-full rounded-none border-y-4 px-4 text-xl shadow-none {page
					.url.pathname === item.link
					? 'border-b-primary'
					: ''}"
			>
				{item.name}
			</a>
		{/each}
	</div>
	<div
		onclick={() => (open = false)}
		class="dropdown dropdown-end sm:dropdown-center dropdown-hover"
		role="button"
		tabindex="0"
		aria-haspopup="true"
		aria-expanded={open}
		onkeydown={(e) => e.key === 'Enter' && (open = false)}
	>
		<div
			class="btn btn-neutral flex h-full cursor-pointer items-center gap-4 rounded-none py-2 shadow-none"
			role="button"
			tabindex="0"
		>
			<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
			<span class="hidden flex-col sm:flex"> jakto054 </span>
		</div>
		<div
			class="card card-border bg-base-100 dropdown-content rounded-box text-base-content top-11 z-1 flex w-56 flex-col justify-start gap-4 p-4 font-light shadow-sm"
			tabindex="-1"
		>
			<div class="flex items-center gap-4">
				<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
				<div>
					<h2 class="font-bold">Jakob Tormalm</h2>
					<h3>jakto054@liu.se</h3>
				</div>
			</div>
			<div class="join">
				<input
					class="join-item checked:bg-primary btn theme-controller checked:!outline-none"
					type="radio"
					name="options"
					aria-label="Mörkt"
					value="dark"
					bind:group={theme}
					onchange={() => saveThemePreference('dark')}
				/>
				<input
					class="join-item btn checked:bg-primary theme-controller checked:!outline-none"
					type="radio"
					name="options"
					aria-label="Ljust"
					value="light"
					bind:group={theme}
					onchange={() => saveThemePreference('light')}
				/>
				<input
					class="join-item btn checked:bg-primary theme-controller checked:!outline-none"
					type="radio"
					name="options"
					aria-label="Auto"
					value="default"
					bind:group={theme}
					onchange={() => saveThemePreference('default')}
				/>
			</div>
			<a href="/settings" class="btn btn-ghost justify-start font-light">Inställningar</a>
			<button class="btn btn-ghost justify-start font-light">Logga ut</button>
		</div>
	</div>
	{#if open}
		<div class="bg-neutral absolute top-12 left-0 z-50 flex w-full flex-col sm:hidden">
			{#each buttons as item (item.name)}
				<a
					href={item.link}
					class="btn btn-ghost rounded-none px-4 py-8 text-2xl {page.url.pathname === item.link
						? 'dark:bg-base-200 bg-base-300 text-base-content'
						: ''}"
				>
					{item.name}
				</a>
			{/each}
		</div>
	{/if}
</div>
