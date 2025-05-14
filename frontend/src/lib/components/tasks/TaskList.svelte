<script lang="ts">
	import TaskCard from './TaskCard.svelte';
	import type { TaskStatus, TaskView } from '$lib/api';
	import { getParam, setParam } from '$lib/params/client';
	import { Triangle } from 'phosphor-svelte';
	import FavoriteStar from './FavoriteStar.svelte';
	import MemberGroup from '../users/MemberGroup.svelte';

	interface Props {
		tasks: TaskView[];
	}

	let { tasks }: Props = $props();

	const sort = $derived(getParam('sort') || 'StartDateDesc');
	const ending = $derived(sort.endsWith('Desc') ? 'Asc' : 'Desc');

	const sortTypes = [
		{ value: 'Favourite', label: 'Favorit', class: 'w-16 max-w-16, p-0 text-center' },
		{ value: 'Name', label: 'Namn' },
		{ value: 'Activity', label: 'Aktivitet' },
		{ value: 'Users', label: 'Användare', class: 'w-40 text-center' },
		{ value: 'StartDate', label: 'Startdatum', class: 'w-32 px-0' },
		{ value: 'EndDate', label: 'Slutdatum', class: 'w-32 px-0' },
		{ value: 'Status', label: 'Status', class: 'w-20 px-0' }
	];

	const translateStatus = (status: TaskStatus) => {
		switch (status) {
			case 'Active':
				return 'Aktiv';
			case 'Archived':
				return 'Arkiverad';
			default:
				return 'Okänd';
		}
	};
</script>

<div class="flex w-full flex-col gap-4 sm:hidden">
	{#each tasks as task (task.id)}
		<TaskCard {task} />
	{/each}
</div>

<div class="hidden h-full justify-between overflow-x-auto text-center sm:flex sm:flex-col">
	<table class="table table-fixed text-left">
		<thead>
			<tr>
				{#each sortTypes as type (type.value)}
					<th class={type.class}>
						<a href={setParam('sort', `${type.value}${ending}`)} class="hover:link">
							{type.label}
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
				<tr class="h-10">
					<td class="w-12">
						<div class="flex h-full w-full items-center justify-center">
							<FavoriteStar {task} />
						</div>
					</td>
					<td class="text-start font-bold" title={task.name}>
						<a href="/tasks/{task.id}" class="link block h-full w-full">
							{task.name}
						</a>
					</td>

					<td title={task.activity}>{task.activity}</td>
					<td>
						<a href="tasks/{task.id}/users">
							<MemberGroup users={task.users} />
						</a>
					</td>
					<td class="px-0">{task.startDate.split('T')[0]}</td>
					<td class="px-0">{task.endDate.split('T')[0]}</td>
					<td class="px-0">{translateStatus(task.status)}</td>
				</tr>
			{/each}
		</tbody>
	</table>
</div>

<style>
	/* make td padding top and bottom 0 */
	td {
		padding-top: 0;
		padding-bottom: 0;
	}
</style>
