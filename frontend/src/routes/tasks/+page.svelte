<script lang="ts">
	import { Plus } from 'phosphor-svelte';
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

<div class=" flex flex-col justify-between gap-4 sm:flex-row sm:gap-0">
	<h1 class="text-2xl font-bold">Uppgifter</h1>
	<div class="flex flex-row items-center justify-between gap-4">
		<label class="input max-w-50">
			<svg class="h-[1em] opacity-50" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"
				><g
					stroke-linejoin="round"
					stroke-linecap="round"
					stroke-width="2.5"
					fill="none"
					stroke="currentColor"
					><circle cx="11" cy="11" r="8"></circle><path d="m21 21-4.3-4.3"></path></g
				></svg
			>
			<input type="search" class="grow" placeholder="Sök" />
		</label>
		<details class="dropdown sm:hidden">
			<summary class="btn m-1">Sortera efter</summary>
			<ul class="menu dropdown-content bg-base-100 rounded-box z-1 w-52 p-2 shadow-sm">
				<li>
					<a href="/tasks?sort=name&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Namn
					</a>
				</li>
				<li>
					<a href="/tasks?sort=activity&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Aktivitet
					</a>
				</li>
				<li>
					<a href="/tasks?sort=status&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Status
					</a>
				</li>
				<li>
					<a href="/tasks?sort=created&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Startdatum
					</a>
				</li>
				<li>
					<a href="/tasks?sort=members&limit={data.pagination.limit}&skip={data.pagination.skip}">
						Medlemmar
					</a>
				</li>
			</ul>
		</details>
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
