<script lang="ts">
	import { page } from '$app/state';
	import { getNumberParam } from '$lib/params';
	import { CaretLeft, CaretRight } from 'phosphor-svelte';

	const PAGE_SIZE = 10;

	type Props = {
		totalPages: number;
	};

	let currentPage = $derived(getNumberParam('page', 1));

	let { totalPages }: Props = $props();

	function getPageUrl(idx: number) {
		if (idx < 1 || idx > totalPages) return '';

		const url = new URL(page.url);
		url.searchParams.set('page', idx.toString());

		return `${url.pathname}?${url.searchParams.toString()}`;
	}

	function getPaginationDisplay(
		currentPage: number,
		totalPages: number
	): ({ type: 'page'; value: number } | { type: 'icon' })[] {
		const pages = [];
		for (let i = 1; i <= totalPages; i++) {
			if (
				i === 1 ||
				i === totalPages ||
				i === currentPage ||
				i === currentPage - 1 ||
				i === currentPage + 1
			) {
				pages.push({ type: 'page' as const, value: i });
			} else if (pages.at(-1)?.type !== 'icon') {
				pages.push({ type: 'icon' as const });
			}
		}

		return pages;
	}
</script>

<div class="flex flex-col gap-4">
	<div class="flex items-center justify-center gap-4">
		<a
			href={getPageUrl(currentPage - 1)}
			class={['btn btn-ghost btn-square', currentPage === 1 && 'text-neutral']}
		>
			<CaretLeft />
		</a>
		<div class="join">
			{#each getPaginationDisplay(currentPage, totalPages) as item, i (i)}
				{#if item.type === 'icon'}
					<button disabled class="join-item btn">...</button>
				{:else}
					<a
						href={getPageUrl(item.value)}
						class={['join-item btn  ', currentPage === item.value ? 'btn-primary' : 'btn-ghost']}
					>
						{item.value}
					</a>
				{/if}
			{/each}
		</div>
		<a
			href={getPageUrl(currentPage + 1)}
			class={['btn btn-ghost btn-square', currentPage === totalPages && 'text-neutral']}
		>
			<CaretRight />
		</a>
	</div>
	<p class="text-muted-foreground text-center text-xs">
		Visar {currentPage * PAGE_SIZE - PAGE_SIZE + 1} till {currentPage * PAGE_SIZE}
	</p>
</div>
