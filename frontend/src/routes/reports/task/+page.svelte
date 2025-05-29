<script lang="ts">
	import { goto } from '$app/navigation';
	import { schemas } from '$lib/api/index.js';
	import ReportTable from '$lib/components/report/ReportTable.svelte';
	import TaskSearch from '$lib/components/times/TaskSearch.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import { getParam, setParam } from '$lib/params.js';
	import { ArrowCounterClockwise } from 'phosphor-svelte';

	let { data } = $props();
</script>

<svelte:head>
	{#if data.reports.length > 0}
		<title>Rapport - {data.reports[0].entity.name}</title>
	{:else}
		<title>Rapport - Uppgifter</title>
	{/if}
</svelte:head>

<div class="flex flex-col gap-2 p-4">
	<div class="flex items-center gap-4">
		<div class="w-full">
			<TaskSearch
				placeholder="Välj enstaka uppgift"
				clearOnSelect={false}
				onselect={async (task) => {
					goto(setParam('task', task.id), { replaceState: true, keepFocus: true });
				}}
				fetchTasks={async (search) => {
					const response = await fetch(`/api/tasks?search=${search}`);
					const tasks = await response.json();
					// Parse and validate the output using Zod schema
					const parsed = schemas.PaginatedOfTaskView.parse(tasks);
					return parsed.items;
				}}
			/>
		</div>
		<a
			class={['btn btn-primary', getParam('task') === null && 'btn-disabled']}
			href={setParam('task', null)}
			data-sveltekit-replacestate
		>
			<ArrowCounterClockwise size="16" />
			Visa alla uppgifter
		</a>
	</div>
	{#each data.reports as report, index (index)}
		<h2 class="mt-4">
			Uppgift: <span class="font-bold"> {report.entity.name} ({report.entity.activity})</span>
		</h2>
		<ReportTable
			rows={report.rows}
			rowName={(row) => `${row.item.name} (${row.item.liuId})`}
			csvTitle="Person (LIUId)"
			csvFilename="Rapport-{report.entity.name}({report.entity
				.activity})-{data.year} (Skapad {data.today})"
		>
			{#snippet formatRowName(user)}
				<a
					href="/user/{user.id}"
					class="flex items-center gap-4 pl-2"
					title="{user.name} ({user.liuId})"
				>
					<UserIcon {user} class="font-normal" />
					<div class="link">
						<h2 class="font-bold">{user.name}</h2>
						<h3 class="font-normal">{user.email}</h3>
					</div>
				</a>
			{/snippet}
		</ReportTable>

		<div class="divider mt-2"></div>
	{:else}
		<div class="w-full gap-4 mt-8 flex-col flex justify-center items-center">
			Ingen data finns
			{#if getParam('excludeEmpty') === null || getParam('excludeEmpty') === 'true'}
				<a
					href={setParam('excludeEmpty', false)}
					data-sveltekit-replacestate
					class="btn btn-success"
				>
					Inkludera tomma rader</a
				>
			{/if}
		</div>
	{/each}
</div>
