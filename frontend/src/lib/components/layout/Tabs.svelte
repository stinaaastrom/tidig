<script lang="ts">
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import type { Snippet } from 'svelte';
	import type { Route } from '$lib/types';

	type Props = {
		routes: Route[];
		children: Snippet;
		replaceState?: boolean;
	};

	let { routes, children, replaceState = true }: Props = $props();

	let visibleRoutes = $derived(routes.filter((route) => !route.hidden));

	let selectedRoute = $state() as string;
</script>

<!-- Mobile select -->
{#if visibleRoutes.length > 1}
	<select
		class="select w-full sm:hidden"
		bind:value={selectedRoute}
		onchange={() => goto(selectedRoute, { replaceState })}
	>
		{#each visibleRoutes as route, index (index)}
			<option
				disabled={route.disabled}
				value={route.href}
				selected={route.href === page.url.pathname}
			>
				{route.label}
			</option>
		{/each}
	</select>
{/if}

<!-- Desktop Tabs -->
<div class="tabs tabs-lift">
	{#each visibleRoutes as route, index (index)}
		<a
			href={route.href}
			class={[
				'tab hidden sm:flex',
				route.href === page.url.pathname && 'tab-active',
				route.disabled && 'tab-disabled'
			]}
			data-sveltekit-replacestate={replaceState}
			data-sveltekit-keepfocus
		>
			{route.label}
		</a>
		<div class="tab-content bg-base-100 border-base-300 p-2 pb-0 sm:p-4">
			{#if route.href === page.url.pathname}
				{@render children()}
			{/if}
		</div>
	{/each}
</div>
