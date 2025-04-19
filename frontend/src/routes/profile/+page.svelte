<script lang="ts">
	import { Info } from 'phosphor-svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import SortMenu from '$lib/components/tasks/SortMenu.svelte';
	import TaskCard from '../../lib/components/tasks/TaskCard.svelte';
	import TaskRow from '../../lib/components/tasks/TaskRow.svelte';
	import Pagination from '$lib/components/tasks/Pagination.svelte';
	import { page } from '$app/state';
	import SortButton from '$lib/components/tasks/SortButton.svelte';
	import ProfileDetails from '$lib/components/profile/ProfileDetails.svelte';

	let { data } = $props();
	let searchQuery = $state('');
	let sortParam = $state('');
	// let isOwnProfile = $state(false);

	$effect(() => {
		const url = page.url;
		searchQuery = url.searchParams.get('searchQuery') || '';
		sortParam = url.searchParams.get('sort') || 'startdate';
		// isOwnProfile = url.searchParams.get('user') === data.session.liuId;
	});

	function sortLink(sort: string) {
		const url = new URL(page.url);
		sort = `${sort}Asc` === sortParam ? `${sort}Desc` : `${sort}Asc`;
		url.searchParams.set('sort', sort);
		return `${url.pathname}?${url.searchParams.toString()}`;
	}
</script>

<div class="flex h-full flex-col items-center justify-between gap-10 sm:gap-30">
	<div class="flex h-full flex-col gap-4">
		<ProfileDetails liuId={data.liuId} />
		<div class=" flex flex-col justify-between gap-4 sm:flex-row sm:gap-0">
			<h1 class="text-2xl font-bold">{data.liuId}'s aktiva uppgifter:</h1>
			<div class="flex flex-row items-center justify-between gap-4">
				<SearchBar {searchQuery} />
				<SortMenu />
				<div
					class="tooltip tooltip-bottom"
					data-tip="För att sortera uppgifter kan du klicka på kolumnnamnen i tabellen. Klicka på stjärnorna för att favorisera en uppgift."
				>
					<Info size="32" />
				</div>
			</div>
		</div>

		<div class="flex flex-col items-center">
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
								<th class="w-1/10 p-0">
									<a href={sortLink('Favorite')} class="justify-left flex w-full gap-2">
										<p>Favorit</p>
										<SortButton {sortParam} name="Favorite" />
									</a>
								</th>
								<th class="w-1/6">
									<a href={sortLink('Name')} class="justify-left flex w-full gap-2">
										<p>Namn</p>
										<SortButton {sortParam} name="Name" />
									</a>
								</th>
								<th>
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
								<th class="w-1/5">
									<a href={sortLink('StartDate')} class="justify-left flex w-full gap-2">
										<p>Startdatum</p>
										<SortButton {sortParam} name="StartDate" />
									</a>
								</th>
								<th>
									<a href={sortLink('Members')} class="justify-left flex w-full gap-2">
										<p>Medlemmar</p>
										<SortButton {sortParam} name="Members" />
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
		</div>
	</div>
	<div class="flex">
		<Pagination totalPages={data.totalPages} />
	</div>
</div>
