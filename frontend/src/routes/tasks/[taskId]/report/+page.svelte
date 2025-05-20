<script lang="ts">
	import ExcludeEmpty from '$lib/components/report/ExcludeEmpty.svelte';
	import ReportTable from '$lib/components/report/ReportTable.svelte';
	import YearSelector from '$lib/components/report/YearSelector.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';

	let { data } = $props();
</script>

<svelte:head>
	<title>Rapport - Alla uppgifter</title>
</svelte:head>

<div class="flex flex-col gap-2 p-4">
	<div class="flex w-full items-center justify-between">
		<h2>Arbetad tid för <span class="font-bold">{data.task.name}</span></h2>
		<div class="flex items-center gap-4">
			<ExcludeEmpty />
			<YearSelector year={data.year} />
		</div>
	</div>

	<ReportTable
		rows={data.rows}
		rowName={(row) => `${row.item.name} (${row.item.liuId})`}
		csvTitle="Person (LIUId)"
		csvFilename="Rapport-{data.task.name}({data.task.activity})-{data.year} (Skapad {data.today})"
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
</div>
