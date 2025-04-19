<script lang="ts">
	import SortButton from './SortButton.svelte';
	import { page } from '$app/state';
	import TaskRow from './TaskRow.svelte';

	let { tasks } = $props();
	let sortParam = $state('');

	function sortLink(sort: string) {
		const url = new URL(page.url);
		sort = `${sort}Asc` === sortParam ? `${sort}Desc` : `${sort}Asc`;
		url.searchParams.set('sort', sort);
		return `${url.pathname}?${url.searchParams.toString()}`;
	}

	$effect(() => {
		const url = page.url;
		sortParam = url.searchParams.get('sort') || 'startdate';
	});
</script>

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
			{#each tasks as task (task.id)}
				<TaskRow {task} />
			{/each}
		</tbody>
	</table>
</div>
