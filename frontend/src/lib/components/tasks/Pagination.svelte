<script lang="ts">
	import { CaretLeft, CaretRight, DotsThree } from 'phosphor-svelte';

	type Props = {
		sortParam?: string;
		searchQuery?: string;
		totalPages: number;
		currentPage: number;
		limit: number;
	};

	let { sortParam, searchQuery, totalPages, limit, currentPage }: Props = $props();

	function getPageUrl(idx: number) {
		if (idx < 1 || idx > totalPages) {
			return '';
		} else {
			const href = `/tasks?${sortParam ? `sort=${sortParam}` : ''} &limit=${limit} &skip=${(idx - 1) * limit} ${searchQuery ? `&searchQuery=${sortParam}` : ''}`;
			return `${href}`;
		}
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
	<div class="join mt-4 items-center justify-center gap-4">
		<a
			href={getPageUrl(currentPage - 1)}
			class="btn btn-ghost rounded-lg"
			class:text-neutral={currentPage === 1}
		>
			<CaretLeft size="24" />
		</a>
		<div class="join">
			{#each getPaginationDisplay(currentPage, totalPages) as item, i (i)}
				{#if item.type === 'icon'}
					<span class="flex h-8 w-8 items-end px-2">
						<DotsThree size="24" />
					</span>
				{:else}
					<a
						href={getPageUrl(item.value)}
						class="join-item btn h-8 w-8"
						class:btn-primary={currentPage === item.value}
						class:btn-ghost={currentPage !== item.value}
					>
						{item.value}
					</a>
				{/if}
			{/each}
		</div>
		<a
			href={getPageUrl(currentPage + 1)}
			class="btn btn-ghost rounded-lg"
			class:text-neutral={currentPage === totalPages}
		>
			<CaretRight size="24" />
		</a>
	</div>
	<p class="text-muted-foreground text-center text-[13px]">
		Visar {currentPage * limit - 9} till {currentPage * limit}
	</p>
</div>
