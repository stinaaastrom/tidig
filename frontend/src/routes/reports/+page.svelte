<script lang="ts">
	import ReportTable from '$lib/components/report/ReportTable.svelte';
	import { setParam } from '$lib/params.js';
	import { ArrowUpRight } from 'phosphor-svelte';

	let { data } = $props();
</script>

<svelte:head>
	<title>Rapport - Alla uppgifter</title>
</svelte:head>

<div class="p-4">
	<h2 class="text-xl">Arbetad tid för alla uppgifter</h2>
	<ReportTable
		rows={data.rows}
		rowName={(row) => `${row.item.name} (${row.item.activity})`}
		csvTitle="Uppgift (Aktivitet)"
		csvFilename="Rapport-Uppgifter-{data.year} (Skapad {data.today})"
	>
		{#snippet formatRowName(task)}
			<div class="flex h-full w-full items-center justify-between pl-2">
				<a href="/tasks/{task.id}" class="link">
					{task.name}
				</a>
				{#if data.session.role === 'Admin'}
					<a href={setParam('task', task.id, '/reports/task')} class="btn btn-sm btn-square">
						<ArrowUpRight size="16" />
					</a>
				{/if}
			</div>
		{/snippet}
	</ReportTable>
</div>
