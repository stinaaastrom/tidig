<script lang="ts">
	import { Menu, Search, X } from 'lucide-svelte';
	import { page } from '$app/state';
	import { onNavigate } from '$app/navigation';

	let open = $state(false);

	onNavigate(() => {
		open = false;
	});

	const buttons = [
		{ name: 'Tidsredovisning', link: '/' },
		{ name: 'Uppgifter', link: '/uppgift' },
		{ name: 'Rapporter', link: '/rapport' },
		{ name: 'Statistik', link: '/statistik' },
		{ name: 'Inställningar', link: '/installningar' }
	];
</script>

<div class="">
	<div
		class="bg-neutral text-neutral-content flex h-12 items-center justify-between px-2 sm:justify-around"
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
					<Menu size="36" />
				{/if}
			</button>
			<Search size="36" />
		</div>
		<div class="hidden h-full gap-4 sm:flex">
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
		<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
	</div>

	{#if open}
		<div class="bg-neutral absolute z-10 flex w-full flex-col shadow-lg sm:hidden">
			{#each buttons as item (item.name)}
				<a href={item.link} class="btn btn-ghost rounded-none px-4 py-8 text-2xl">
					{item.name}
				</a>
			{/each}
		</div>
	{/if}
</div>
