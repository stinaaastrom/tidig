<script lang="ts">
	import type { GuideItem } from './types';

	let { title, content, src, alt }: GuideItem = $props();
</script>

<div class="flex flex-col items-center p-6 sm:p-8">
	<h2 class="mb-4 text-2xl font-bold">{title}</h2>
	<p class="prose text-md">{content}</p>

	{#if src}
		<img {src} {alt} class="mb-4 max-w-full rounded" />
	{/if}
</div>
