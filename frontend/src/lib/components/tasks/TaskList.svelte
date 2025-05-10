<script lang="ts">
	import TaskCard from './TaskCard.svelte';
	import type { TaskView } from '$lib/api';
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
		{ value: 'Favorite', label: 'Favorit', class: 'w-16 max-w-16, p-0' },
		{ value: 'Name', label: 'Namn', class: 'w-1/4' },
		{ value: 'Activity', label: 'Aktivitet', class: 'w-1/4' },
		{ value: 'Users', label: 'Användare' },
		{ value: 'StartDate', label: 'Startdatum' },
		{ value: 'EndDate', label: 'Slutdatum' },
		{ value: 'Status', label: 'Status' }
	];

	const translateStatus = (status: string) => {
		// Archived -> Arkiverad
		// Active -> Aktiv
		if (status === 'Archived') return 'Arkiverad';
		if (status === 'Active') return 'Aktiv';
		return '';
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
						<a href={setParam('sort', `${type.value}${ending}`)}>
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
				<tr class="h-[65px]">
					<td class="w-12 max-w-12 p-0">
						<FavoriteStar {task} />
					</td>
					<td class=" text-start font-bold" title={task.name}>
						<a href="/tasks/{task.id}" class="hover:underline">
							{task.name}
						</a>
					</td>

					<td title={task.activity}>{task.activity}</td>
					<td>
						<a href="tasks/{task.id}/users">
							<MemberGroup users={task.users} />
						</a>
					</td>
					<td>{task.startDate.split('T')[0]}</td>
					<td>{task.endDate.split('T')[0]}</td>
					<td>{translateStatus(task.status)}</td>
				</tr>
			{/each}
		</tbody>
	</table>
</div>
