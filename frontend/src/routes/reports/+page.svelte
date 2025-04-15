<script lang="ts">
	import SettingMultiToggle from '$lib/components/settings/SettingMultiToggle.svelte';
	import Uppgift from '$lib/components/tasks/TaskReportView.svelte';
	import type { PageProps } from './$types';
	import { MagnifyingGlass, X } from 'phosphor-svelte';
	import type { User } from '$lib/types';
	import { taskInsertSchema, taskStatusEnum, taskUpdateSchema } from '$lib/db/schema';
	import MemberGroup from '$lib/components/tasks/MemberGroup.svelte';

	let { data } = $props();
	type Task = (typeof data.tasks)[number];

	let activeTab: 'personer' | 'uppgift' = $state('uppgift');

	let selectedTasks = $state<Task[]>([]);
	let chosenTasks = $state<Task[]>([]);

	let chosenMembers = $state<MemberGroup[]>([]);

	function chooseTask(task: Task) {
		if (!selectedTasks.includes(task)) {
			selectedTasks = [...selectedTasks, task];
		}
	}

	function confirmSelectedTasks() {
		const newTasks = selectedTasks.filter((t) => !chosenTasks.some((c) => c.id === t.id));
		chosenTasks = [...chosenTasks, ...newTasks];
		selectedTasks = [];
	}

	const options = [
		{ id: '1', name: 'John Johnson' },
		{ id: '2', name: 'Bob Andersson' },
		{ id: '3', name: 'Grupp A' },
		{ id: '4', name: 'Grupp B' }
	];
	let selectedPeople = $state('');

	let users: User[] = $state([]);

	async function searchUsers(taskIds: string[]) {
		// POST to  /api/users
		const response = await fetch(`/api/users`, {
			method: 'POST',
			body: JSON.stringify({ taskIds }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		if (response.ok) {
			const data: User[] = await response.json();
			users = [...users, ...data];
		}
	}
</script>

<!-- Header -->
<h1 class="text-2xl font-bold">Rapporter</h1>

<!-- Controls -->
<!-- Tabs -->
<div class="tabs tabs-lift">
	<input
		type="radio"
		name="report_tabs"
		class="tab"
		aria-label="Uppgifter"
		value="info"
		checked={true}
	/>

	<div class="tab-content border-base-300 p-4">
		{#if activeTab === 'uppgift'}
			<div class="tooltip tooltip-bottom" data-tip="Sök uppgift">
				<button class="btn btn-square">
					<MagnifyingGlass size="16" />
				</button>
			</div>
		{/if}

		<!-- Task viewer -->
		<!-- Scrollable task box -->
		<div class="flex justify-between">
			<h2 class="pt-4 text-lg font-bold">Uppgifter</h2>
		</div>
		<div class="flex flex-col items-center gap-4 pt-2">
			<div class="border-base-300 max-h-[600px] w-full overflow-y-auto rounded-lg border p-4">
				<div class="flex flex-col gap-4">
					{#if data.tasks.filter((task) => !chosenTasks.some((c) => c.id === task.id)).length > 0}
						{#each data.tasks.filter((task) => !chosenTasks.some((c) => c.id === task.id)) as task (task.id)}
							<!-- svelte-ignore a11y_click_events_have_key_events -->
							<!-- svelte-ignore a11y_no_static_element_interactions -->
							<div
								class="cursor-pointer"
								onclick={() => {
									if (selectedTasks.some((t) => t.id === task.id)) {
										selectedTasks = selectedTasks.filter((t) => t.id !== task.id);
									} else {
										selectedTasks = [...selectedTasks, task];
									}
								}}
							>
								<Uppgift {task} selected={selectedTasks.some((t) => t.id === task.id)} />
							</div>
						{/each}
					{:else}
						<p class="text-sm text-gray-500">Inga uppgifter tillgängliga att välja.</p>
					{/if}
				</div>
			</div>
		</div>
		<div class="flex justify-between gap-2 pt-4">
			<button
				class="btn btn-primary"
				onclick={confirmSelectedTasks}
				disabled={selectedTasks.length === 0}
			>
				{selectedTasks.length === 1 ? 'Välj uppgift' : `Välj ${selectedTasks.length} uppgifter`}
			</button>
		</div>

		<div class="flex justify-between pt-16">
			<h2 class="text-lg font-bold">Valda uppgifter</h2>
		</div>
		<!-- Chosen tasks -->
		<div class="flex flex-col items-center gap-4 pt-2">
			<div class="border-base-300 max-h-[400px] w-full overflow-y-auto rounded-lg border p-4">
				{#if chosenTasks.length > 0}
					<div class="flex flex-col gap-4">
						{#each chosenTasks as task}
							<div class="flex items-center justify-between gap-2">
								<Uppgift {task} />
								<div class="tooltip tooltip-bottom z-20" data-tip="Ta bort">
									<button
										class="btn btn-square btn-sm btn-error"
										type="button"
										onclick={() => {
											chosenTasks = chosenTasks.filter((t) => t.id !== task.id);
										}}
									>
										<X size="12" />
									</button>
								</div>
							</div>
						{/each}
					</div>
				{:else}
					<p class="text-sm text-gray-500">Inga uppgifter valda ännu.</p>
				{/if}
			</div>
		</div>
	</div>

	<!-- Members Tab -->
	<input
		type="radio"
		name="report_tabs"
		class="tab"
		aria-label="Medlemmar"
		value="info2"
		disabled={chosenTasks.length === 0}
	/>

	<div class="tab-content border-base-300 p-4">
		<!-- Searchbar -->
		<div class="flex justify-between">
			<h2 class="text-lg font-bold">Personer & Grupper</h2>
		</div>
		<div class="pt-2">
			<select class="select select-lg w-full max-w-sm" bind:value={selectedPeople}>
				<option disabled selected value="">Sök efter person / grupp</option>
				{#each options as option}
					<option value={option.id}>{option.name}</option>
				{/each}
			</select>
		</div>
		<div class="pt-4">
			<div class="border-base-300 max-h-[500px] w-full overflow-y-auto rounded-lg border p-4">
				{#if selectedPeople}
					<p class="text-lg">Vald: {options.find((o) => o.id === selectedPeople)?.name}</p>
				{:else}
					<p class="text-base text-gray-500">Ingen person vald</p>
				{/if}
			</div>
		</div>
	</div>
</div>

<!-- Buttons below -->
<div class="flex justify-between gap-2 pt-8">
	<button class="btn btn-primary" disabled={selectedPeople.length === 0}>Skapa rapport</button>
</div>
