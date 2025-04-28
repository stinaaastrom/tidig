<script lang="ts">
	import { page } from '$app/state';
	import type { Snippet } from 'svelte';

	type Route = {
		href: string;
		label: string;
		disabled?: boolean;
	};

	type Props = {
		routes: Route[];
		children: Snippet;
	};

	let { routes, children }: Props = $props();
</script>

<div class="tabs tabs-lift">
	{#each routes as route, index (index)}
		<svelte:element
			this={route.disabled ? 'button' : 'a'}
			href={route.href}
			class:tab-active={route.href === page.url.pathname}
			class="tab"
			data-sveltekit-replacestate
			data-sveltekit-keepfocus
			{...route.disabled ? { disabled: true } : {}}
		>
			{route.label}
		</svelte:element>
		<div class="tab-content bg-base-100 border-base-300 p-4 pb-0">
			{#if route.href === page.url.pathname && children}
				{@render children()}
			{/if}
		</div>
	{/each}
</div>
