<script lang="ts">
	import { Plus } from 'phosphor-svelte';
	import TaskCard from '../../lib/components/tasks/TaskCard.svelte';
	import TaskRow from '../../lib/components/tasks/TaskRow.svelte';
	import Pagination from '$lib/components/tasks/Pagination.svelte';
	import type { PageProps } from './$types';
	import { browser } from '$app/environment';

	let { data }: PageProps = $props();
	let sortParam = $state('');

	if (browser) {
		const url = new URL(window.location.href);
		sortParam = url.searchParams.get('sort') || '';
	}
</script>

<h1 class="text-2xl font-bold">Uppgifter</h1>
<div class="bg-base-200 rounded-box flex items-center justify-between p-4 font-medium">
	<span> Skapa ny </span>
	<a href="/tasks/new" class="btn btn-primary btn-lg btn-square">
		<Plus size="24" />
	</a>
</div>

<!-- Small screen -->
<div class="flex flex-col gap-4 text-center sm:hidden">
	{#each data.tasks as task (task.id)}
		<TaskCard {task} />
	{/each}

	<!-- Pagination for small screens -->
	<Pagination {sortParam} {data} />
</div>

<!-- Big screen -->
<div class="hidden overflow-x-auto text-center sm:block">
	<table class="table-zebra table table-fixed text-left">
		<!-- head -->
		<thead>
			<tr>
				<th class="w-1/4">
					<a href="/tasks?sort=name&limit={data.pagination.limit}&skip=0"> Namn </a>
				</th>
				<th>
					<a href="/tasks?sort=activity&limit={data.pagination.limit}&skip=0"> Aktivitet </a>
				</th>
				<th>
					<a href="/tasks?sort=status&limit={data.pagination.limit}&skip=0"> Status </a>
				</th>
				<th>
					<a href="/tasks?sort=start&limit={data.pagination.limit}&skip=0"> Start </a>
				</th>
				<th>
					<a href="/tasks?sort=members&limit={data.pagination.limit}&skip=0"> Medlemmar </a>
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
	<Pagination {sortParam} {data} />
</div>
