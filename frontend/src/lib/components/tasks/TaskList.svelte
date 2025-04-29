<script lang="ts">
	import SortButton from './SortButton.svelte';
	import Pagination from './Pagination.svelte';
	import { page } from '$app/state';
	import TaskRow from './TaskRow.svelte';
	import TaskCard from './TaskCard.svelte';
	import type { TaskView } from '$lib/api';

	interface Props {
		data: {
			liuId: string;
			tasks: TaskView[];
			totalPages: number;
		};
	}

	let { data }: Props = $props();
	let sortParam = $state('');

	function sortLink(sort: string) {
		const url = new URL(page.url);
		const newSort = `${sort}Asc` === sortParam ? `${sort}Desc` : `${sort}Asc`;
		url.searchParams.set('sort', newSort);
		return `${url.pathname}?${url.searchParams.toString()}`;
	}

	$effect(() => {
		const url = page.url;
		sortParam = url.searchParams.get('sort') || 'StartDate';
	});
</script>

<div class="flex w-full flex-col gap-4 sm:hidden">
	{#each data.tasks as task (task.id)}
		<TaskCard {task} />
	{/each}
	{#if data.totalPages > 1}
		<Pagination totalPages={data.totalPages} />
	{/if}
</div>

<div class="hidden h-full justify-between overflow-x-auto text-center sm:flex sm:flex-col">
	<table class="table table-fixed text-left">
		<thead>
			<tr>
				<th class="w-1/10 p-0">
					<a href={sortLink('Favourite')} class="justify-left flex w-full gap-2">
						<p>Favorit</p>
						<SortButton {sortParam} name="Favourite" />
					</a>
				</th>
				<th class="w-1/4">
					<a href={sortLink('Name')} class="justify-left flex w-full gap-2">
						<p>Namn</p>
						<SortButton {sortParam} name="Name" />
					</a>
				</th>
				<th class="w-1/4">
					<a href={sortLink('Activity')} class="justify-left flex w-full gap-2">
						<p>Aktivitet</p>
						<SortButton {sortParam} name="Activity" />
					</a>
				</th>
				<th>
					<a href={sortLink('Status')} class="justify-left flex w-full gap-2">
						<p>Status</p>
						<SortButton {sortParam} name="Status" />
					</a>
				</th>
				<th>
					<a href={sortLink('Users')} class="justify-left flex w-full gap-2">
						<p>Medlemmar</p>
						<SortButton {sortParam} name="Users" />
					</a>
				</th>
				<th>
					<a href={sortLink('StartDate')} class="justify-left flex w-full gap-2">
						<p>Startdatum</p>
						<SortButton {sortParam} name="StartDate" />
					</a>
				</th>
			</tr>
		</thead>
		<tbody>
			{#each data.tasks as task (task.id)}
				<TaskRow {task} liuId={data.liuId} />
			{/each}
		</tbody>
	</table>
	{#if data.totalPages > 1}
		<Pagination totalPages={data.totalPages} />
	{/if}
</div>
