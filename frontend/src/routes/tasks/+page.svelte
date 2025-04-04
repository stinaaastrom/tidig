<script lang="ts">
	import { Plus } from 'phosphor-svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import SortMenu from '$lib/components/tasks/SortMenu.svelte';
	import TaskCard from '../../lib/components/tasks/TaskCard.svelte';
	import TaskRow from '../../lib/components/tasks/TaskRow.svelte';
	import Pagination from '$lib/components/tasks/Pagination.svelte';
	import type { PageProps } from './$types';
	import { page } from '$app/state';

	let { data }: PageProps = $props();
	let sortParam = $state('');

	$effect(() => {
		const url = page.url;
		sortParam = url.searchParams.get('sort') || '';
	});
</script>

<svelte:head>
	<title>Uppgifter</title>
</svelte:head>

<div class=" flex flex-col justify-between gap-4 sm:flex-row sm:gap-0">
	<h1 class="text-2xl font-bold">Uppgifter</h1>
	<div class="flex flex-row items-center justify-between gap-4">
		<SearchBar tasks={data.tasks} />
		<SortMenu {...data.pagination} />
	</div>
</div>

<div class="bg-base-200 rounded-box flex items-center justify-between p-4 font-medium">
	<span> Skapa ny </span>
	<a href="/tasks/new" class="btn btn-primary btn-lg btn-square">
		<Plus size="24" />
	</a>
</div>

<!-- Small screen -->
<div class="flex flex-col items-center gap-4 sm:hidden">
	{#each data.tasks as task (task.id)}
		<TaskCard {task} />
	{/each}

	<!-- Pagination for small screens -->
	<Pagination {sortParam} {...data.pagination} />
</div>

<!-- Big screen -->
<div class="hidden overflow-x-auto text-center sm:block">
	<table class="table-zebra table table-fixed text-left">
		<!-- head -->
		<thead>
			<tr>
				<th class="w-1/5">
					<a href="/tasks?sort=name&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Namn
					</a>
				</th>
				<th>
					<a href="/tasks?sort=activity&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Aktivitet
					</a>
				</th>
				<th>
					<a href="/tasks?sort=status&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Status
					</a>
				</th>
				<th>
					<a href="/tasks?sort=created&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Startdatum
					</a>
				</th>
				<th>
					<a href="/tasks?sort=members&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Medlemmar
					</a>
				</th>
				<th></th>
			</tr>
		</thead>
		<!-- body -->
		<tbody>
			{#each data.tasks as task (task.id)}
				<TaskRow {task} />
			{/each}
		</tbody>
	</table>

	<!-- Pagination for big screens -->
	<Pagination {sortParam} {...data.pagination} />
</div>
