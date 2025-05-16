<script lang="ts">
	import { page } from '$app/state';
	import { Bug } from 'phosphor-svelte';

	// Console log the error message to help with debugging
	$effect(() => {
		console.error(`Error: '${page.error?.message}'`);
	});
</script>

<div class="flex h-full w-full flex-col items-center justify-center gap-4">
	<span class="flex flex-col items-center gap-2 text-2xl sm:text-4xl">
		<Bug class="size-40" /> Oops något gick fel!
	</span>
	<h1>{page.status} {page.error?.message}</h1>

	{#if page.error?.json}
		Se konsolen för mer information.
	{/if}
</div>

<style>
	:global(.shiki) {
		overflow-x: scroll;
	}
</style>
