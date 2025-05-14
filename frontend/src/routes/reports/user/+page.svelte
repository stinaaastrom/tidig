<script lang="ts">
	import { goto } from '$app/navigation';
	import Table from '$lib/components/report/Table.svelte';
	import UserSearch from '$lib/components/tasks/UserSearch.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	// import UserMultiSelect from '$lib/components/report/UserMultiSelect.svelte';
	import { getParam, setParam } from '$lib/params/client';
	import { ArrowCounterClockwise } from 'phosphor-svelte';

	let { data } = $props();
</script>

<svelte:head>
	{#if data.reports.length > 0}
		<title>Rapport - {data.reports[0].entity.name}</title>
	{:else}
		<title>Rapport - Användare</title>
	{/if}
</svelte:head>

<div class="flex flex-col gap-2 p-4">
	<div class="flex items-center gap-4">
		<div class="w-full">
			<UserSearch
				clearOnSelect={false}
				placeholder="Välj enstaka användare"
				onselect={async (user) => {
					goto(setParam('user', user.id), { replaceState: true, keepFocus: true });
				}}
			/>
		</div>
		<a
			class={['btn btn-primary', getParam('user') === null && 'btn-disabled']}
			href={setParam('user', null)}
			data-sveltekit-replacestate
		>
			<ArrowCounterClockwise size="16" />
			Visa alla användare
		</a>
	</div>
	<!-- <UserMultiSelect
		value={data.userIds}
		selectedUsers={data.users}
		onselect={(taskIds) => {
			goto(setParam('task', taskIds), { replaceState: true, keepFocus: true });
		}}
	/> -->
	<!-- <Table rows={data.rows} /> -->
	{#each data.reports as report, index (index)}
		<a href="/user/{report.entity.id}" class="mt-4 flex items-center gap-2">
			<UserIcon user={report.entity} />
			<div class="link">
				<div>{report.entity.name} ({report.entity.liuId})</div>
				<div class="text-xs font-semibold opacity-60">{report.entity.email}</div>
			</div>
		</a>
		<Table
			rows={report.rows}
			rowName={(row) => `${row.item.name} (${row.item.activity})`}
			csvTitle="Uppgift (Aktivitet)"
			csvFilename="Rapport-{report.entity.name}({report.entity
				.liuId})-{data.year} (Skapad {data.today})"
		>
			{#snippet formatRowName(task)}
				<a href="/tasks/{task.id}" class="link h-full w-full pl-2">
					{task.name}
				</a>
			{/snippet}
		</Table>
		<div class="divider"></div>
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
