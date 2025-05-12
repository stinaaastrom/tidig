<script lang="ts">
	import { goto } from '$app/navigation';
	import Table from '$lib/components/report/Table.svelte';
	// import TaskMultiSelect from '$lib/components/report/TaskMultiSelect.svelte';
	import TaskSearch from '$lib/components/times/TaskSearch.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import { getParam, setParam } from '$lib/params/client';
	import { ArrowCounterClockwise } from 'phosphor-svelte';

	let { data } = $props();
</script>

<div class="flex flex-col gap-2 p-4">
	<div class="flex items-center gap-4">
		<div class="w-full">
			<TaskSearch
				placeholder="Välj enstaka uppgift"
				clearOnSelect={false}
				onselect={async (task) => {
					goto(setParam('task', task.id), { replaceState: true, keepFocus: true });
				}}
			/>
		</div>
		<button
			class="btn btn-primary"
			disabled={getParam('task') === null}
			onclick={() => {
				goto(setParam('task', null), { replaceState: true, keepFocus: true });
			}}
		>
			<ArrowCounterClockwise size="16" />
			Visa alla uppgifter
		</button>
	</div>
	<!-- <TaskMultiSelect
		value={data.taskIds}
		selectedTasks={data.tasks}
		onselect={(taskIds) => {
			goto(setParam('task', taskIds), { replaceState: true, keepFocus: true });
		}}
	/> -->
	<!-- <Table rows={data.rows} /> -->
	{#each data.reports as report, index (index)}
		<h2 class="mt-4">
			Uppgift: <span class="font-bold"> {report.entity.name} ({report.entity.activity})</span>
		</h2>
		<Table
			rows={report.rows}
			csvRowName={(row) => `${row.item.name} (${row.item.liuId})`}
			csvTitle="Person (LIUId)"
		>
			{#snippet title(user)}
				<a
					href="/users/{user.id}"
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
		</Table>

		<div class="divider mt-2"></div>
	{:else}
		<div class="w-full gap-4 mt-8 flex-col flex justify-center items-center">
			Ingen data finns
			<div class="flex gap-4 items-center">
				{#if getParam('excludeEmpty') === null || getParam('excludeEmpty') === 'true'}
					<a href={setParam('excludeEmpty', false)} class="btn btn-success">
						Inkludera tomma rapporter</a
					>
				{/if}
				{#if getParam('task') !== null}
					<button
						class="btn btn-primary"
						onclick={() => {
							goto(setParam('task', null), { replaceState: true, keepFocus: true });
						}}
					>
						<ArrowCounterClockwise size="16" />
						Visa alla uppgifter
					</button>
				{/if}
			</div>
		</div>
	{/each}
</div>
