<script lang="ts">
	import Pagination from './Pagination.svelte';
	import { page } from '$app/state';
	import TaskRow from './TaskRow.svelte';
	import TaskCard from './TaskCard.svelte';
	import type { TaskView } from '$lib/api';
	import { setParam } from '$lib/state.svelte';
	import { Triangle } from 'phosphor-svelte';

	interface Props {
		liuId: string;
		tasks: TaskView[];
		totalPages: number;
	}

	let { liuId, tasks, totalPages }: Props = $props();

	const sort = $derived(page.url.searchParams.get('sort') || 'StartDateDesc');
	const ending = $derived(sort.endsWith('Desc') ? 'Asc' : 'Desc');

	const sortTypes = [
		{ value: 'Favorite', class: 'w-1/10, p-0' },
		{ value: 'Name', class: 'w-1/4' },
		{ value: 'Activity', class: 'w-1/4' },
		{ value: 'Status', class: '' },
		{ value: 'Users', class: '' },
		{ value: 'StartDate', class: '' }
	];
</script>

<div class="flex w-full flex-col gap-4 sm:hidden">
	{#each tasks as task (task.id)}
		<TaskCard {task} />
	{/each}
	{#if totalPages > 1}
		<Pagination {totalPages} />
	{/if}
</div>

<div class="hidden h-full justify-between overflow-x-auto text-center sm:flex sm:flex-col">
	<table class="table table-fixed text-left">
		<thead>
			<tr>
				{#each sortTypes as type (type.value)}
					<th class={type.class}>
						<a
							href={setParam('sort', `${type.value}${ending}`)}
							class="justify-left flex w-full gap-2"
						>
							<p>{type.value}</p>
							<!-- Show triangle up when ascending sort-->
							<button
								class={{
									hidden: !sort.startsWith(type.value),
									'rotate-180': sort.endsWith('Desc')
								}}
							>
								<Triangle size="12" weight="fill" />
							</button>
						</a>
					</th>
				{/each}
			</tr>
		</thead>
		<tbody>
			{#each tasks as task (task.id)}
				<TaskRow {task} {liuId} />
			{/each}
		</tbody>
	</table>
	{#if totalPages > 1}
		<Pagination {totalPages} />
	{/if}
</div>
