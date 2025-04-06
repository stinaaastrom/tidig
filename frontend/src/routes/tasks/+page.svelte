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
	let searchQuery = $state('');

	$effect(() => {
		const url = page.url;
		sortParam = url.searchParams.get('sort') || '';
		searchQuery = url.searchParams.get('searchQuery') || '';
	});
</script>

<svelte:head>
	<title>Uppgifter</title>
</svelte:head>

<div class=" flex flex-col justify-between gap-4 sm:flex-row sm:gap-0">
	<h1 class="text-2xl font-bold">Uppgifter</h1>
	<div class="flex flex-row items-center justify-between gap-4">
		<SearchBar {searchQuery} />
		<SortMenu {...data.pagination} {searchQuery} />
	</div>
</div>

<div class="bg-base-200 rounded-box flex items-center justify-between p-4 font-medium">
	<span> Skapa ny </span>
	<a href="/tasks/new" class="btn btn-primary btn-lg btn-square">
		<Plus size="24" />
	</a>
</div>

<!-- Checking if there are tasks to display -->
{#if data.tasks.length > 0}
	<!-- Small screen task list -->
	<div class="flex flex-col items-center gap-4 sm:hidden">
		{#each data.tasks as task (task.id)}
			<TaskCard {task} />
		{/each}
		<Pagination {sortParam} {searchQuery} {...data.pagination} />
	</div>

	<!-- Big screen task list -->
	<div class="hidden overflow-x-auto text-center sm:block">
		<table class="table-zebra table table-fixed text-left">
			<thead>
				<tr>
					<th class="w-1/5">
						<a
							href="/tasks?sort=name&limit={data.pagination.limit}&skip={data.pagination
								.skip}&searchQuery={searchQuery}"
						>
							Namn
						</a>
					</th>
					<th>
						<a
							href="/tasks?sort=activity&limit={data.pagination.limit}&skip={data.pagination
								.skip}&searchQuery={searchQuery}"
						>
							Aktivitet
						</a>
					</th>
					<th>
						<a
							href="/tasks?sort=status&limit={data.pagination.limit}&skip={data.pagination
								.skip}&searchQuery={searchQuery}"
						>
							Status
						</a>
					</th>
					<th class="w-1/5">
						<a
							href="/tasks?sort=created&limit={data.pagination.limit}&skip={data.pagination
								.skip}&searchQuery={searchQuery}"
						>
							Startdatum
						</a>
					</th>
					<th>
						<a
							href="/tasks?sort=members&limit={data.pagination.limit}&skip={data.pagination
								.skip}&searchQuery={searchQuery}"
						>
							Medlemmar
						</a>
					</th>
					<th></th>
				</tr>
			</thead>
			<tbody>
				{#each data.tasks as task (task.id)}
					<TaskRow {task} />
				{/each}
			</tbody>
		</table>
		<Pagination {sortParam} {searchQuery} {...data.pagination} />
	</div>
{:else}
	<!-- No tasks found -->
	<div class="text-base-content mt-8 text-center text-lg opacity-60">Inga uppgifter hittades.</div>
{/if}
