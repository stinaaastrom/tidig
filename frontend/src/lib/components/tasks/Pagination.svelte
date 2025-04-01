<script>
	export let sortParam = '';
	export let data = {
		pagination: {
			totalPages: 1,
			limit: 10,
			currentPage: 1
		}
	};
</script>

<div class="join mt-4">
	{#each Array(data.pagination.totalPages) as _, i}
		{@const idx = i + 1}
		<a
			href="/tasks?limit={data.pagination.limit}&skip={(idx - 1) * data.pagination.limit}{sortParam
				? `&sort=${sortParam}`
				: ''}"
			class={data.pagination.currentPage === idx
				? 'join-item btn btn-primary'
				: 'join-item btn btn-ghost'}
		>
			{idx}
		</a>
	{/each}
</div>
