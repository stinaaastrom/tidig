<script lang="ts">
	import ExcludeEmpty from '$lib/components/report/ExcludeEmpty.svelte';
	import ReportTable from '$lib/components/report/ReportTable.svelte';
	import YearSelector from '$lib/components/report/YearSelector.svelte';

	let { data } = $props();
</script>

<svelte:head>
	<title>Rapport - Alla uppgifter</title>
</svelte:head>

<div class="flex flex-col gap-2 p-4">
	<div class="flex w-full items-center justify-between">
		<h2>Arbetad tid för <span class="font-bold">{data.user.name}</span></h2>
		<div class="flex items-center gap-4">
			<ExcludeEmpty />
			<YearSelector year={data.year} />
		</div>
	</div>

	<ReportTable
		rows={data.rows}
		rowName={(row) => `${row.item.name} (${row.item.activity})`}
		csvTitle="Uppgift (Aktivitet)"
		csvFilename="Rapport-{data.user.name}({data.user.liuId})-{data.year} (Skapad {data.today})"
	>
		{#snippet formatRowName(task)}
			<a href="/tasks/{task.id}" class="link h-full w-full pl-2">
				{task.name}
			</a>
		{/snippet}
	</ReportTable>
</div>
