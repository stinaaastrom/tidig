<script lang="ts">
	import FilterBox from '$lib/components/tasks/FilterBox.svelte';
	import FilterSelect from '$lib/components/tasks/FilterSelect.svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import SortSelect from '$lib/components/tasks/SortSelect.svelte';
	import TaskList from '$lib/components/tasks/TaskList.svelte';

	let { data } = $props();
</script>

<!-- Table description -->
<div class="flex w-full flex-col gap-4">
	<div class="flex w-full flex-col justify-between text-center sm:hidden">
		<SearchBar />
		<div class="">
			<FilterSelect />
			<SortSelect />
		</div>
	</div>

	<!-- Big screen -->
	<div class="hidden w-full flex-row items-center justify-between sm:flex">
		<div class="flex w-full flex-row justify-between">
			<FilterBox />
		</div>
	</div>
</div>

<div class="flex h-full w-full flex-col gap-4">
	<div class="flex h-full flex-col items-center justify-between">
		<!-- Checking if there are tasks to display -->
		{#if data.tasks.length > 0}
			<TaskList tasks={data.tasks} />
		{:else}
			<!-- No tasks found -->
			<div class="text-base-content mt-8 text-center text-lg opacity-60">
				Inga uppgifter hittades.
			</div>
		{/if}
	</div>
</div>
<!-- <Pagination totalPages={data.totalPages} /> -->
