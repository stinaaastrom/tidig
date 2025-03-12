<script lang="ts">
	import { List, MagnifyingGlass, X } from 'phosphor-svelte';
	import { page } from '$app/state';
	import { onNavigate } from '$app/navigation';

	let open = $state(true);
	let mode: 'auto'| 'light' | 'dark' = $state("auto");

	onNavigate(() => {
		open = false;
	});

	const buttons = [
		{ name: 'Tidsredovisning', link: '/' },
		{ name: 'Uppgifter', link: '/tasks' },
		{ name: 'Rapporter', link: '/reports' },
		{ name: 'Statistik', link: '/statistics' }
		// { name: 'Inställningar', link: '/settings' }
	];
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
				class="btn btn-ghost h-full rounded-none px-4 text-xl {page.url.pathname === item.link
					? 'dark:bg-base-200 bg-base-300 text-base-content'
					: ''}"
			>
				{item.name}
			</a>
		{/each}
	</div>
	<!-- <button class="btn btn-ghost flex h-full items-center gap-4 py-2 cursor-pointer relative">
		<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
		<span class="hidden flex-col sm:flex"> jakto054 </span>
		<div class="absolute bg-neutral top-12 w-fit flex flex-col justify-start text-left p-4 gap-4">
			<div class="flex">
				<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
				<div>
					<h2>Jakob Tormalm</h2>
					<h3>jakto054@liu.se</h3>
				</div>

			</div>
			<a>Inställningar</a>
			<a>Logga ut</a>
		</div>
	</button> -->
	<div class="dropdown">
		<div class="btn btn-ghost flex h-full items-center gap-4 py-2 cursor-pointer" role="button" tabindex="0">
			<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
			<span class="hidden flex-col sm:flex"> jakto054 </span>
			
		</div>
		<!-- <ul tabindex="0" class="dropdown-content menu bg-base-100 rounded-box z-1 w-52 p-2 shadow-sm">
		  <li><a>Item 1</a></li>
		  <li><a>Item 2</a></li>
		</ul> -->
		<div class="card card-border bg-base-100 top-11 w-56 flex flex-col justify-start text-left p-4 gap-4 dropdown-content menu bg-base-100 rounded-box z-1 w-52 p-2 shadow-sm font-light text-base-content" tabindex="0">
			<div class="flex gap-4 items-center">
				<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
				<div >
					<h2 class="font-bold">Jakob Tormalm</h2>
					<h3>jakto054@liu.se</h3>
				</div>

			</div>
			<div class="join">
				<button onclick={()=> mode='dark'} class="btn join-item font-medium" class:btn-primary={mode==='dark'}>Mörkt</button>
				<button onclick={()=> mode='light'} class="btn join-item font-medium" class:btn-primary={mode==='light'}>Ljust</button>
				<button onclick={()=> mode='auto'} class="btn join-item font-medium" class:btn-primary={mode==='auto'}>Auto</button>
			  </div>
			<a href="/settings" class="justify-start btn btn-ghost font-light">Inställningar</a>
			<button class="justify-start btn btn-ghost font-light">Logga ut</button>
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
