<script lang="ts">
	import TaskList from '$lib/components/tasks/TaskList.svelte';
	import { Info, Plus } from 'phosphor-svelte';
	import type { TaskView } from '$lib/api';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import SortMenu from '$lib/components/tasks/SortMenu.svelte';
	import ActiveCheckBox from '$lib/components/tasks/ActiveCheckBox.svelte';

	type Props = {
		data: {
			liuId: string;
			tasks: TaskView[];
			totalPages: number;
			filteredBy: string;
		};
	};

	let { data }: Props = $props();
</script>

<svelte:head>
	<title>Uppgifter</title>
</svelte:head>

<div class="flex h-full w-full flex-col items-center justify-between gap-10 sm:gap-4">
	<!-- Header for the tasks page -->
	<div class="flex w-full flex-row">
		<div class="flex w-full flex-row gap-4">
			<h1 class="text-2xl font-bold">Uppgifter</h1>
			<div
				class="tooltip tooltip-bottom"
				data-tip="För att sortera uppgifter kan du klicka på kolumnnamnen i tabellen. Klicka på stjärnorna för att favorisera en uppgift."
			>
				<Info size="32" />
			</div>
		</div>

		<a href="/tasks/new" class="btn btn-primary btn-md hidden items-center gap-2 sm:flex">
			<p>Skapa ny uppgift</p>
			<Plus size="24" />
		</a>
	</div>

	<div class="flex h-full w-full flex-col gap-4">
		<!-- Small screen -->
		<div class="flex flex-col justify-between gap-4 sm:hidden">
			<div class="flex w-full flex-row justify-between">
				<SearchBar />
				<SortMenu {data} />
			</div>
		</div>

		<!-- Big screen -->
		<div class="hidden w-full flex-row items-center justify-between sm:flex">
			<div class="flex w-full flex-row justify-between">
				<SearchBar />
				<ActiveCheckBox {data} />
			</div>
		</div>

		<a href="/tasks/new" class="btn btn-primary btn-md flex items-center gap-2 sm:hidden">
			<p>Skapa ny uppgift</p>
			<Plus size="24" />
		</a>

		<!-- Task list with pagination -->
		<div class="flex h-full flex-col items-center justify-between">
			<!-- Checking if there are tasks to display -->
			{#if data.tasks.length > 0}
				<!-- Small screen task list -->
				<TaskList {data} />
			{:else}
				<!-- No tasks found -->
				<div class="text-base-content mt-8 text-center text-lg opacity-60">
					Inga uppgifter hittades.
				</div>
			{/if}
		</div>
	</div>
</div>
