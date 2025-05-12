<script lang="ts">
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import type { Snippet } from 'svelte';

	type Route = {
		href: string;
		label: string;
		disabled?: boolean;
		hidden?: boolean;
	};

	type Props = {
		routes: Route[];
		children: Snippet;
		replaceState?: boolean;
	};

	let { routes, children, replaceState = true }: Props = $props();

	let visibleRoutes = $derived(routes.filter((route) => !route.hidden));

	let selectedRoute = $state() as string;
</script>

{#if visibleRoutes.length > 1}
	<select
		class="select w-full sm:hidden"
		bind:value={selectedRoute}
		onchange={() => goto(selectedRoute, { replaceState })}
	>
		{#each visibleRoutes as route, index (index)}
			<option
				value={route.href}
				selected={route.href === page.url.pathname}
				disabled={route.disabled}
			>
				{route.label}
			</option>
		{/each}
	</select>
{/if}
<div class="tabs tabs-lift">
	{#each visibleRoutes as route, index (index)}
		<!-- a tag cant be disabled
		if tab needs to be disabled generate a button element instead -->
		<svelte:element
			this={route.disabled ? 'button' : 'a'}
			href={route.href}
			class:tab-active={route.href === page.url.pathname}
			class="tab hidden sm:flex"
			data-sveltekit-replacestate={replaceState}
			data-sveltekit-keepfocus
			{...route.disabled ? { disabled: true } : {}}
		>
			{route.label}
		</svelte:element>
		<div class="tab-content bg-base-100 border-base-300 p-2 pb-0 sm:p-4">
			{#if route.href === page.url.pathname && children}
				{@render children()}
			{/if}
		</div>
	{/each}
</div>
