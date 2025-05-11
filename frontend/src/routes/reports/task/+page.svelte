<script lang="ts">
	import { goto } from '$app/navigation';
	import Table from '$lib/components/report/Table.svelte';
	import TaskMultiSelect from '$lib/components/report/TaskMultiSelect.svelte';
	import { setParam } from '$lib/params/client';

	let { data } = $props();
</script>

<div class="flex flex-col gap-2 p-4">
	<h2 class="text-xl">Arbetad tid för uppgifter</h2>
	<!-- <TaskSearch
		onselect={(user) => {
			goto(setParam('task', user.id), { replaceState: true });
		}}
	/> -->
	<TaskMultiSelect
		value={data.taskIds}
		selectedTasks={data.tasks}
		onselect={(taskIds) => {
			goto(setParam('task', taskIds), { replaceState: true, keepFocus: true });
		}}
	/>
	<!-- <Table rows={data.rows} /> -->
	{#each data.reports as report, index (index)}
		<div class="mt-4 text-xl">
			Uppgift: <span class="font-bold"> {report.task.name}</span>
		</div>
		<Table rows={report.userReports} />
		<div class="divider"></div>
	{/each}
</div>
