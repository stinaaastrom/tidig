<script lang="ts">
	import TaskCard from './TaskCard.svelte';
	import type { TaskStatus, TaskView, UserView } from '$lib/api';
	import { getParam, setParam } from '$lib/params/client';
	import { UserPlus, UserMinus, Triangle } from 'phosphor-svelte';
	import FavoriteStar from './FavoriteStar.svelte';
	import MemberGroup from '../users/MemberGroup.svelte';
	import { invalidateAll } from '$app/navigation';
	import { toast } from 'svelte-sonner';
	import { page } from '$app/state';

	type Props = {
		data: {
			tasks: TaskView[];
		};
	};

	let { data }: Props = $props();

	const sort = $derived(getParam('sort') || 'StartDateDesc');
	const ending = $derived(sort.endsWith('Desc') ? 'Asc' : 'Desc');

	const sortTypes = [
		{ value: 'Favorite', label: 'Favorit', class: 'w-16 max-w-16, p-0 text-center' },
		{ value: 'Name', label: 'Namn' },
		{ value: 'Activity', label: 'Aktivitet' },
		{ value: 'Users', label: 'Användare', class: 'w-40 text-center' },
		{ value: 'StartDate', label: 'Startdatum', class: 'w-32' },
		{ value: 'EndDate', label: 'Slutdatum', class: 'w-32' },
		{ value: 'Status', label: 'Status', class: 'w-32' }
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

	async function addUser(user: UserView, taskId: string) {
		// POST to  /api/task/{addUser
		await fetch(`/api/task/${taskId}/addUser`, {
			method: 'POST',
			body: JSON.stringify({ userId: user.liuId }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		await invalidateAll();
		toast.success(`Användaren ${user.name} (${user.liuId}) har lagts till`);
	}

	async function removeUser(user: UserView, taskId: string) {
		// POST to  /api/task/{taskId}/removeUser
		await fetch(`/api/task/${taskId}/removeUser`, {
			method: 'POST',
			body: JSON.stringify({ userId: user.liuId }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		await invalidateAll();
		toast.success(`Användare ${user.name} (${user.liuId}) borttagen`);
	}
</script>

<div class="flex w-full flex-col gap-4 sm:hidden">
	{#each data.tasks as task (task.id)}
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
				<th class="w-12"></th>
			</tr>
		</thead>
		<tbody>
			{#each data.tasks as task (task.id)}
				<tr class="h-12">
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
					<td>{task.startDate.split('T')[0]}</td>
					<td>{task.endDate.split('T')[0]}</td>
					<td>{translateStatus(task.status)}</td>
					<td>
						{#if task.isMember}
							<button
								class="btn btn-error btn-square"
								onclick={() => removeUser(page.data.session.user, task.id)}
							>
								<UserMinus size="24" />
							</button>
						{:else}
							<button
								class="btn btn-primary btn-square"
								onclick={() => addUser(page.data.session.user, task.id)}
							>
								<UserPlus size="24" />
							</button>
						{/if}
					</td>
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
