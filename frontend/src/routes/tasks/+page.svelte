<script lang="ts">
	import { Plus, Triangle } from 'phosphor-svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import SortMenu from '$lib/components/tasks/SortMenu.svelte';
	import TaskCard from '../../lib/components/tasks/TaskCard.svelte';
	import TaskRow from '../../lib/components/tasks/TaskRow.svelte';
	import Pagination from '$lib/components/tasks/Pagination.svelte';
	import type { PageProps } from './$types';
	import { page } from '$app/state';

	let { data }: PageProps = $props();
	let searchQuery = $state('');
	let currentPage = $state(0);
	let sortParam = $state('');

	const totalPages = 100;

	$effect(() => {
		const url = page.url;
		searchQuery = url.searchParams.get('searchQuery') || '';
		currentPage = Number(url.searchParams.get('currentPage') || 0);
		sortParam = url.searchParams.get('sort') || 'startdate';
	});

	function sortLink(sort: string) {
		sort = `${sort}Asc` === sortParam ? `${sort}Desc` : `${sort}Asc`;
		const href = `/tasks?sort=${sort}&currentPage=${currentPage}&searchQuery=${searchQuery}`;
		return `${href}`;
	}
</script>

<svelte:head>
	<title>Uppgifter</title>
</svelte:head>

<div class=" flex flex-col justify-between gap-4 sm:flex-row sm:gap-0">
	<h1 class="text-2xl font-bold">Uppgifter</h1>
	<div class="flex flex-row items-center justify-between gap-4">
		<SearchBar {searchQuery} />
		<SortMenu {currentPage} {searchQuery} />
	</div>
</div>

<div class="bg-base-200 rounded-box flex items-center justify-between p-4 font-medium">
	<span> Skapa ny </span>
	<a href="/tasks/new" class="btn btn-primary btn-lg btn-square">
		<Plus size="24" />
	</a>
</div>

<div class="flex h-full flex-col items-center justify-between">
	<!-- Checking if there are tasks to display -->
	{#if data.tasks.length > 0}
		<!-- Small screen task list -->
		<div class="flex w-full flex-col gap-4 sm:hidden">
			{#each data.tasks as task (task.id)}
				<TaskCard {task} />
			{/each}
		</div>

		<!-- Big screen task list -->
		<div class="hidden overflow-x-auto text-center sm:block">
			<table class="table table-fixed text-left">
				<thead>
					<tr>
						<th class="w-1/5">
							<a href={sortLink('name')} class="justify-left flex w-full gap-4">
								<p>Namn</p>
								<button
									class={sortParam === 'nameAsc'
										? 'rotate-180'
										: sortParam === 'nameDesc'
											? 'rotate-0'
											: 'hidden'}><Triangle size="16" weight="fill" /></button
								>
							</a>
						</th>
						<th>
							<a href={sortLink('activity')} class="justify-left flex w-full gap-4">
								<p>Aktivitet</p>
								<button
									class={sortParam === 'activityAsc'
										? 'rotate-180'
										: sortParam === 'activityDesc'
											? 'rotate-0'
											: 'hidden'}><Triangle size="16" weight="fill" /></button
								>
							</a>
						</th>
						<th>
							<a href={sortLink('status')} class="justify-left flex w-full gap-4">
								<p>Status</p>
								<button
									class={sortParam === 'statusAsc'
										? 'rotate-180'
										: sortParam === 'statusDesc'
											? 'rotate-0'
											: 'hidden'}><Triangle size="16" weight="fill" /></button
								>
							</a>
						</th>
						<th class="w-1/5">
							<a href={sortLink('startDate')} class="justify-left flex w-full gap-4">
								<p>Startdatum</p>
								<button
									class={sortParam === 'startDateAsc'
										? 'rotate-180'
										: sortParam === 'startDateDesc'
											? 'rotate-0'
											: 'hidden'}><Triangle size="16" weight="fill" /></button
								>
							</a>
						</th>
						<th>
							<a href={sortLink('members')} class="justify-left flex w-full gap-4">
								<p>Medlemmar</p>
								<button
									class={sortParam === 'membersAsc'
										? 'rotate-180'
										: sortParam === 'membersDesc'
											? 'rotate-0'
											: 'hidden'}><Triangle size="16" weight="fill" /></button
								>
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
		</div>
	{:else}
		<!-- No tasks found -->
		<div class="text-base-content mt-8 text-center text-lg opacity-60">
			Inga uppgifter hittades.
		</div>
	{/if}
	<div class="flex flex-0">
		<Pagination {sortParam} {totalPages} {searchQuery} />
	</div>
</div>
