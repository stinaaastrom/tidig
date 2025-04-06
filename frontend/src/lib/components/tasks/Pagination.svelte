<script lang="ts">
	type Props = {
		sortParam?: string;
		searchQuery?: string;
		totalPages: number;
		currentPage: number;
		limit: number;
	};

	let { sortParam, searchQuery, totalPages, limit, currentPage }: Props = $props();
</script>

<div class="join mt-4">
	{#each Array(totalPages) as _, i (i)}
		{@const idx = i + 1}
		<a
			href="/tasks?{sortParam ? `sort=${sortParam}` : ''}&limit={limit}&skip={(idx - 1) *
				limit}&searchQuery={searchQuery}"
			class={currentPage === idx ? 'join-item btn btn-primary' : 'join-item btn btn-ghost'}
		>
			{idx}
			{console.log(_)}
		</a>
	{/each}
</div>
