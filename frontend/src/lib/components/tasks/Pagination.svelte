<script lang="ts">
	import { CaretLeft, CaretRight, DotsThree } from 'phosphor-svelte';

	type Props = {
		sortParam?: string;
		searchQuery?: string;
		totalPages: number;
		currentPage: number;
		limit: number;
	};

	let { sortParam, searchQuery, limit, currentPage }: Props = $props();

	const totalPages = 20;

	let pagination: ({ type: 'page'; value: number } | { type: 'icon' })[] = $state([]);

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

	$effect(() => {
		pagination = getPaginationDisplay(currentPage, totalPages);
	});
</script>

<div class="flex flex-col gap-4">
	<div class="join mt-4 items-center justify-center gap-4">
		<a
			href={getPageUrl(currentPage - 1)}
			class="rounded-lg {currentPage === 1 ? 'btn btn-ghost text-neutral' : 'btn btn-ghost'}"
		>
			<CaretLeft size="24" />
		</a>
		<div class="join">
			{#each pagination as item, i (i)}
				{#if item.type === 'icon'}
					<span class="flex w-16 items-end px-2">
						<DotsThree size="24" />
					</span>
				{:else}
					<a
						href={getPageUrl(item.value)}
						class="w-16 {currentPage === item.value
							? 'join-item btn btn-primary'
							: 'join-item btn btn-ghost'}"
					>
						{item.value}
					</a>
				{/if}
			{/each}
		</div>
		<a
			href={getPageUrl(currentPage + 1)}
			class="rounded-lg {currentPage === totalPages
				? 'btn btn-ghost text-neutral'
				: 'btn btn-ghost'}"
		>
			<CaretRight size="24" />
		</a>
	</div>
	<p class="text-muted-foreground text-center text-[13px]">
		Visar {currentPage} av {totalPages}
	</p>
</div>
