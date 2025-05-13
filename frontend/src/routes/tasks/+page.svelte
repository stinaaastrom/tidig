<script lang="ts">
	import TaskList from '$lib/components/tasks/TaskList.svelte';
	import { Plus, Book } from 'phosphor-svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import FilterBox from '$lib/components/tasks/FilterBox.svelte';
	import SortSelect from '$lib/components/tasks/SortSelect.svelte';
	import FilterSelect from '$lib/components/tasks/FilterSelect.svelte';
	import Pagination from '$lib/components/tasks/Pagination.svelte';
	import GuideDialog from '$lib/components/GuideDialog.svelte';
	import { taskManual } from '$lib/manuals/taskManual.js';

	let { data } = $props();

	let guide: { open(): void };
</script>

<svelte:head>
	<title>Uppgifter</title>
</svelte:head>

<!-- Header for the tasks page -->
<div class="flex w-full items-center">
	<div class="flex w-full flex-row items-center gap-2">
		<h1 class="text-2xl font-bold">Uppgifter</h1>
		<div
			class="tooltip tooltip-bottom z-50 flex hidden items-center gap-4 sm:flex"
			data-tip="Öppna manual."
		>
			<Book class="btn btn-sm btn-primary" onclick={() => guide.open()}></Book>
		</div>
	</div>
	{#if data.session.role === 'Admin'}
		<a href="/tasks/new" class="btn btn-primary btn-md hidden items-center gap-1 sm:flex">
			<p>Skapa ny uppgift</p>
			<Plus size="16" weight="bold" />
		</a>
	{/if}
</div>

<div class="flex h-full w-full flex-col gap-4">
	<!-- Small screen -->
	<div class="flex w-full flex-col justify-between text-center sm:hidden">
		<div class="flex w-full flex-col justify-between gap-4">
			<a href="/tasks/new" class="btn btn-primary btn-md flex items-center gap-1 sm:hidden">
				<p>Skapa ny uppgift</p>
				<Plus size="16" weight="bold" />
			</a>
			<SearchBar />
		</div>
		<div class="">
			<FilterSelect />

			<SortSelect />
		</div>
	</div>

	<!-- Big screen -->
	<div class="hidden w-full flex-row items-center justify-between sm:flex">
		<FilterBox />
	</div>

	<!-- Task list with pagination -->
	<div class="flex h-full flex-col items-center justify-between">
		<!-- Checking if there are tasks to display -->
		{#if data.tasks.length > 0}
			<!-- Small screen task list -->
			<TaskList tasks={data.tasks} />
		{:else}
			<!-- No tasks found -->
			<div class="text-base-content mt-8 text-center text-lg opacity-60">
				Inga uppgifter hittades.
			</div>
		{/if}
	</div>
</div>
{#if data.totalPages > 1}
	<Pagination totalPages={data.totalPages} />
{/if}

<!-- GuideDialog dialog -->
<GuideDialog bind:this={guide} pages={taskManual} />
