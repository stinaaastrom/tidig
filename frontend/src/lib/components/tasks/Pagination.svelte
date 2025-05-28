<script lang="ts">
	import { DEFAULT } from '$lib';
	import { getNumberParam, setParam } from '$lib/params';
	import { CaretLeft, CaretRight } from 'phosphor-svelte';

	const ELLIPSIS_PAGE_RANGE = 2;

	type PageItem = { type: 'page'; page: number } | { type: 'icon' };

	type Props = {
		total: number;
	};

	let { total }: Props = $props();

	let current = $derived(getNumberParam('page', 1));
	let pageSize = $derived(getNumberParam('pageSize', DEFAULT.pageSize));

	// When called in the filter we use range 2 when selecting all pages, so if there is some space
	// between the current page and the first or last page, we show the ellipsis.
	// When called in the mapping we use range 1, to correctly label ellipsis pages.
	const shouldShowPage = (page: number, includeSideAmount = 1) =>
		page === 1 || page === total || Math.abs(page - current) <= includeSideAmount;

	const pageItems: PageItem[] = $derived(
		Array.from({ length: total }, (_, i) => i + 1)
			.filter((page) => shouldShowPage(page, ELLIPSIS_PAGE_RANGE))
			.map((page) => ({
				type: shouldShowPage(page) ? 'page' : 'icon',
				page: page
			}))
	);
</script>

<div class="flex flex-col gap-4">
	<div class="flex items-center justify-center gap-4">
		<a href={setParam('page', Math.max(current - 1, 1))} class="btn btn-ghost btn-square">
			<CaretLeft />
		</a>
		<div class="join">
			{#each pageItems as item, index (index)}
				{#if item.type === 'icon'}
					<button disabled class="join-item btn">...</button>
				{:else}
					<a
						href={setParam('page', item.page)}
						class={['join-item btn  ', current === item.page ? 'btn-primary' : 'btn-ghost']}
					>
						{item.page}
					</a>
				{/if}
			{/each}
		</div>
		<a href={setParam('page', Math.min(current + 1, total))} class="btn btn-ghost btn-square">
			<CaretRight />
		</a>
	</div>
	<p class="text-muted-foreground text-center text-xs">
		Visar {current * pageSize - pageSize + 1} till {current * pageSize}
	</p>
</div>
