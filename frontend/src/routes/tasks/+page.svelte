<script lang="ts">
	import { Plus } from 'phosphor-svelte';
	import TaskCard from '../../lib/components/tasks/TaskCard.svelte';
	import TaskRow from '../../lib/components/tasks/TaskRow.svelte';
	import type { PageProps } from './$types';
	import { browser } from '$app/environment';

	let { data }: PageProps = $props();

	let pageSize = 10;
	let totalItems = data.tasks.length;
	let totalPages = Math.ceil(totalItems / pageSize);
	let currentPage = $state(1);
	if (browser) {
		let url = new URL(window.location.href);
		const skip = Number(url.searchParams.get('skip')) || 0;
		currentPage = Math.floor(skip / pageSize); // Will be 0 if skip is 0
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
	<div class="pagination">
		{#each Array(totalPages) as _, idx}
			<a
				href="/tasks?limit={pageSize}&skip={pageSize * idx}"
				class={currentPage === idx ? 'btn btn-primary' : 'btn btn-ghost'}
			>
				{idx + 1}
			</a>
		{/each}
	</div>
</div>

<!-- Big screen -->
<div class="hidden overflow-x-auto text-center sm:block">
	<table class="table text-left">
		<!-- head -->
		<thead>
			<tr>
				<th>
					<a href="/tasks?sort=name"> Namn </a>
				</th>
				<th>
					<a href="/tasks?sort=activity"> Aktivitet </a>
				</th>
				<th>
					<a href="/tasks?sort=status"> Status </a>
				</th>
				<th>
					<a href="/tasks?sort=start"> Start </a>
				</th>
				<th>
					<a href="/tasks?sort=members"> Medlemmar </a>
				</th>
				<th></th>
			</tr>
		</thead>
		<tbody>
			<!-- row 1 -->
			{#each data.tasks as task (task.id)}
				<TaskRow {task} />
			{/each}
		</tbody>
	</table>
	<div class="pagination">
		{#each Array(totalPages) as _, idx}
			<a
				href="/tasks?limit={pageSize}&skip={pageSize * idx}"
				class={currentPage === idx ? 'btn btn-primary' : 'btn btn-ghost'}
			>
				{idx + 1}
			</a>
		{/each}
	</div>
</div>
