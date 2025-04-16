<script lang="ts">
	import { ArrowRight, List, MagnifyingGlass, Minus, X } from 'phosphor-svelte';
	import { page } from '$app/state';
	import { onNavigate } from '$app/navigation';
	import type { ThemeController } from '$lib/state.svelte';

	type Props = {
		theme: ThemeController;
	};

	let { theme }: Props = $props();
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
	$effect(() => {
		const oneYearFromNow = new Date();
		oneYearFromNow.setFullYear(oneYearFromNow.getFullYear() + 1);
		document.cookie = `theme=${theme.selectedTheme}; expires=${oneYearFromNow.toUTCString()}; path=/`;
	});
</script>

<div class="navbar bg-neutral text-neutral-content shadow-sm">
	<!-- Mobile Navigation -->
	<div class="navbar-start">
		<div class="dropdown">
			<button
				type="button"
				class="btn btn-ghost sm:hidden"
				onclick={() => (open = !open)}
				onkeydown={(e) => e.key === 'Enter' && (open = !open)}
			>
				{#if open}
					<X size="36" />
				{:else}
					<List size="36" />
				{/if}
			</button>
			{#if open}
				<ul
					class="menu menu-compact dropdown-content bg-neutral text-neutral-content rounded-box mt-3 w-72 p-4 text-xl shadow"
				>
					{#each buttons as item (item.name)}
						{@const isActive =
							page.url.pathname.startsWith(item.link) &&
							(item.link !== '/' || page.url.pathname === '/')}

						<li>
							<a
								href={item.link}
								class={`flex items-center justify-between px-4 py-6 ${isActive ? 'border-primary border-l-4' : ''}`}
							>
								<span>{item.name}</span>
								{#if isActive}
									<Minus />
								{:else}
									<ArrowRight />
								{/if}
							</a>
						</li>
					{/each}
				</ul>
			{/if}
		</div>
		<button class="btn btn-ghost sm:hidden" type="button">
			<MagnifyingGlass size="36" />
		</button>
	</div>

	<!-- Desktop Navigation -->
	<div class="navbar-center hidden sm:flex">
		{#each buttons as item (item.name)}
			{@const isActive =
				page.url.pathname.startsWith(item.link) && (item.link !== '/' || page.url.pathname === '/')}
			<a
				href={item.link}
				class="btn btn-neutral focus-visible:outline-primary h-full rounded-none border-y-4 px-4 text-xl shadow-none"
				class:border-b-primary={isActive}
			>
				{item.name}
			</a>
		{/each}
	</div>

	<!-- Profile Dropdown -->
	<div class="navbar-end">
		<div class="dropdown dropdown-end">
			<button type="button" class="btn btn-ghost flex items-center gap-4">
				<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
				<span class="hidden sm:flex">jakto054</span>
			</button>
			<div
				class="card card-bordered dropdown-content rounded-box bg-base-100 text-base-content z-10 mt-3 w-56 p-4 shadow-sm"
			>
				<div class="flex items-center gap-4">
					<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
					<div>
						<h2 class="font-bold">Jakob Tormalm</h2>
						<h3>jakto054@liu.se</h3>
					</div>
				</div>
				<div class="join mt-2">
					<input
						class="join-item checked:bg-primary btn theme-controller checked:!outline-none"
						type="radio"
						name="options"
						aria-label="Mörkt"
						value="dark"
						bind:group={theme.selectedTheme}
					/>
					<input
						class="join-item btn checked:bg-primary theme-controller checked:!outline-none"
						type="radio"
						name="options"
						aria-label="Ljust"
						value="light"
						bind:group={theme.selectedTheme}
					/>
					<input
						class="join-item btn checked:bg-primary theme-controller checked:!outline-none"
						type="radio"
						name="options"
						aria-label="Auto"
						value="default"
						bind:group={theme.selectedTheme}
					/>
				</div>
				<a href="/settings" class="btn btn-ghost mt-2 justify-start font-light">Inställningar</a>
				<button class="btn btn-ghost justify-start font-light">Logga ut</button>
			</div>
		</div>
	</div>
</div>
