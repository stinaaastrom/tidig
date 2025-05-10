<script lang="ts">
	import { getRandomQuote } from '$lib/data/quotes';

	type Props = {
		seed: string;
	};

	let { seed }: Props = $props();

	let quote = $derived(getRandomQuote(seed));
</script>

<blockquote class="flex flex-col items-end gap-2">
	<p>"{quote.text}"</p>
	<footer class="text-sm italic">- {quote.author}</footer>
</blockquote>
