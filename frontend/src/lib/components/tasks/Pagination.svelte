<script lang="ts">
	type Props = {
		sortParam?: string;
		totalPages: number;
		currentPage: number;
		limit: number;
	};

	let { sortParam, totalPages, limit, currentPage }: Props = $props();
</script>

<div class="join mt-4">
	{#each Array(totalPages) as _, i}
		{@const idx = i + 1}
		<a
			href="/tasks?{sortParam ? `sort=${sortParam}` : ''}&limit={limit}&skip={(idx - 1) * limit}"
			class={currentPage === idx ? 'join-item btn btn-primary' : 'join-item btn btn-ghost'}
		>
			{console.log('sortparam', sortParam)}
			{idx}
		</a>
	{/each}
</div>
