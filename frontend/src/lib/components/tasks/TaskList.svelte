<script lang="ts">
	import { enhance } from '$app/forms';
	import { DEFAULT } from '$lib';
	import type { TaskStatus, TaskView, schemas } from '$lib/api';
	import { getParam, setParam } from '$lib/params';
	import MemberGroup from '../users/MemberGroup.svelte';
	import FavoriteStar from './FavoriteStar.svelte';
	import TaskCard from './TaskCard.svelte';
	import { Triangle, UserMinus, UserPlus } from 'phosphor-svelte';
	import { twMerge } from 'tailwind-merge';
	import type { z } from 'zod';

	type SortValue = z.infer<typeof schemas.TaskSortedBy>;

	type SortType = {
		asc: SortValue;
		desc: SortValue;
		label: string;
		class?: string;
	};

	type Props = {
		tasks: TaskView[];
	};

	let { tasks }: Props = $props();

	const sort = $derived(getParam('sort') || DEFAULT.sortedBy) as SortValue;

	const sortTypes: SortType[] = [
		{ asc: 'FavouriteAsc', desc: 'FavouriteDesc', label: 'Favorit', class: 'w-16 max-w-16 p-0' },
		{ asc: 'NameAsc', desc: 'NameDesc', label: 'Namn' },
		{ asc: 'ActivityAsc', desc: 'ActivityDesc', label: 'Aktivitet' },
		{ asc: 'UsersAsc', desc: 'UsersDesc', label: 'Användare', class: 'w-40 text-center' },
		{ asc: 'StartDateAsc', desc: 'StartDateDesc', label: 'Startdatum', class: 'w-24 px-0' },
		{ asc: 'EndDateAsc', desc: 'EndDateDesc', label: 'Slutdatum', class: 'w-24 px-0' },
		{ asc: 'StatusAsc', desc: 'StatusDesc', label: 'Status', class: 'w-20 px-0' }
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
				{#each sortTypes as sortType (sortType.asc)}
					<th class={sortType.class}>
						<a
							href={setParam('sort', sort === sortType.desc ? sortType.asc : sortType.desc)}
							class="hover:link"
						>
							{sortType.label}
							<button class={twMerge(['rotate-180', sort === sortType.asc && 'rotate-0'])}>
								<Triangle
									size="10"
									weight={[sortType.asc, sortType.desc].includes(sort) ? 'fill' : 'regular'}
								/>
							</button>
						</a>
					</th>
				{/each}
				<th class="w-24 px-0"></th>
			</tr>
		</thead>
		<tbody>
			{#each tasks as task (task.id)}
				<tr class="h-12">
					<td class="w-12">
						<div class="flex h-full w-full items-center">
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
						<a href="/tasks/{task.id}/users">
							<MemberGroup users={task.users} />
						</a>
					</td>
					<td class="px-0">{task.startDate.split('T')[0]}</td>
					<td class="px-0">{task.endDate.split('T')[0]}</td>
					<td class="px-0">{translateStatus(task.status)}</td>
					<td class="px-0">
						<form
							method="POST"
							action="/tasks/{task.id}/users?/{task.isMember ? 'remove' : 'add'}"
							use:enhance
						>
							<button
								class={['btn btn-sm flex font-mono', task.isMember ? 'btn-info' : 'btn-success']}
								type="submit"
							>
								{#if task.isMember}
									Lämna&nbsp
									<UserMinus size="16" />
								{:else}
									Gå med
									<UserPlus size="16" />
								{/if}
							</button>
						</form>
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
