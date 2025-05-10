<script lang="ts">
	import { page } from '$app/state';
	import { Bug } from 'phosphor-svelte';
	import { dev } from '$app/environment';
	import { codeToHtml } from 'shiki';
	import { onMount } from 'svelte';

	let html = $state();

	onMount(async () => {
		html = await codeToHtml(page.error?.json ?? '', {
			lang: 'javascript',
			theme: 'vitesse-dark'
		});
	});
</script>

<div class="flex h-full w-full flex-col items-center justify-center gap-4">
	<span class="flex flex-col items-center gap-2 text-2xl sm:text-4xl">
		<Bug class="size-40" /> Oops något gick fel!
	</span>
	<h1>{page.status} {page.error?.message}</h1>
	<!-- {page.error?.stack} -->

	{#if dev && page.error?.json}
		<div class="bg-base-100 border-base-300 collapse-arrow collapse border">
			<input type="checkbox" />
			<div class="collapse-title font-semibold">Visa detaljer om fel:</div>
			<div class="collapse-content w-full overflow-x-scroll">
				<!-- eslint-disable-next-line svelte/no-at-html-tags -->
				{@html html}
			</div>
		</div>
	{/if}
</div>

<style>
	:global(.shiki) {
		overflow-x: scroll;
	}
</style>
