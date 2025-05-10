<script lang="ts">
	import TaskList from '$lib/components/tasks/TaskList.svelte';
	import { Info, Plus } from 'phosphor-svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import FilterBox from '$lib/components/tasks/FilterBox.svelte';
	import SortSelect from '$lib/components/tasks/SortSelect.svelte';
	import FilterSelect from '$lib/components/tasks/FilterSelect.svelte';

	let { data } = $props();
</script>

<svelte:head>
	<title>Uppgifter</title>
</svelte:head>

<div class="flex h-full w-full flex-col items-center justify-between gap-10 sm:gap-4">
	<!-- Header for the tasks page -->
	<div class="flex w-full flex-row px-4">
		<div class="flex w-full flex-row gap-4">
			<h1 class="text-2xl font-bold">Uppgifter</h1>
			<div
				class="tooltip tooltip-bottom hidden sm:flex"
				data-tip="För att sortera uppgifter kan du klicka på kolumnnamnen i tabellen. Klicka på stjärnorna för att favorisera en uppgift."
			>
				<Info size="32" />
			</div>
		</div>
		{#if data.session.role === 'Admin'}
			<a
				href="/tasks/new"
				class="btn btn-primary btn-md hidden h-10 items-center gap-2 text-lg sm:flex"
			>
				<p>Skapa ny uppgift</p>
				<Plus size="24" weight="bold" />
			</a>
		{/if}
	</div>

	<div class="flex h-full w-full flex-col gap-4">
		<!-- Small screen -->
		<div class="flex w-full flex-col justify-between text-center sm:hidden">
			<div class="flex w-full flex-col justify-between gap-4">
				<a
					href="/tasks/new"
					class="btn btn-primary btn-md flex h-10 items-center gap-2 text-lg sm:hidden"
				>
					<p>Skapa ny uppgift</p>
					<Plus size="24" weight="bold" />
				</a>
				<SearchBar />
			</div>
			<div class="">
				<FilterSelect userRole={data.session.role} isProfile={false} />

				<SortSelect />
			</div>
		</div>

		<!-- Big screen -->
		<div class="hidden w-full flex-row items-center justify-between sm:flex">
			<FilterBox userRole={data.session.role} isProfile={false} />
		</div>

		<!-- Task list with pagination -->
		<div class="flex h-full flex-col items-center justify-between">
			<!-- Checking if there are tasks to display -->
			{#if data.tasks.length > 0}
				<!-- Small screen task list -->
				<TaskList liuId={data.session.user.liuId} tasks={data.tasks} totalPages={data.totalPages} />
			{:else}
				<!-- No tasks found -->
				<div class="text-base-content mt-8 text-center text-lg opacity-60">
					Inga uppgifter hittades.
				</div>
			{/if}
		</div>
	</div>
</div>
