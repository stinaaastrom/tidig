<script lang="ts">
	import SettingMultiToggle from '$lib/components/settings/SettingMultiToggle.svelte';
	import Uppgift from '$lib/components/tasks/TaskReportView.svelte';
	import type { PageProps } from './$types';
	import { MagnifyingGlass, X } from 'phosphor-svelte';

	let { data }: PageProps = $props();
	type Task = (typeof data.tasks)[number];

	let activeTab: 'personer' | 'uppgift' = $state('uppgift');

	let selectedTasks = $state<Task[]>([]);
	let chosenTasks = $state<Task[]>([]);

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
</script>

<!-- Header -->
<h1 class="text-2xl font-bold">Rapporter</h1>

<!-- Controls -->

<div class="flex w-full items-center justify-between gap-4 pt-8">
	<!-- Tabs -->
	<div class="flex justify-center gap-2">
		<div class="flex gap-2 rounded-xl">
			<div class="tooltip tooltip-bottom">
				<button
					class="btn btn-md {activeTab === 'uppgift'
						? 'btn-secondary opacity-100'
						: 'btn-base-200'}"
					onclick={() => (activeTab = 'uppgift')}
				>
					Uppgift
				</button>
			</div>
			<div class="tooltip tooltip-bottom">
				<button
					class="btn btn-md {activeTab === 'personer'
						? 'btn-secondary opacity-100'
						: 'btn-base-200'}"
					onclick={() => (activeTab = 'personer')}
				>
					Personer
				</button>
			</div>
		</div>
	</div>
	{#if activeTab === 'uppgift'}
		<div class="tooltip tooltip-bottom" data-tip="Sök uppgift">
			<button class="btn btn-square">
				<MagnifyingGlass size="16" />
			</button>
		</div>
	{/if}
</div>

<!-- Searchbar -->
{#if activeTab === 'personer'}
	<select class="select select-lg w-full max-w-sm" bind:value={selectedPeople}>
		<option disabled selected value="">Grupp eller person</option>
		{#each options as option}
			<option value={option.id}>{option.name}</option>
		{/each}
	</select>
	<div class="border-base-300 max-h-[500px] w-full overflow-y-auto rounded-lg border p-4">
		{#if selectedPeople}
			<p class="text-lg">Vald: {options.find((o) => o.id === selectedPeople)?.name}</p>
		{:else}
			<p class="text-base text-gray-500">Ingen vald</p>
		{/if}
	</div>
{/if}

<!-- Task viewer -->
{#if activeTab === 'uppgift'}
	<!-- Scrollable task box -->
	<div class="flex justify-between">
		<h2 class="text-lg font-bold">Uppgifter</h2>
	</div>
	<div class="flex flex-col items-center gap-4">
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
	<div class="flex flex-col items-center gap-4">
		<div class="border-base-300 max-h-[600px] w-full overflow-y-auto rounded-lg border p-4">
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
{/if}

<!-- Buttons below -->
<div class="flex justify-between gap-2 pt-4">
	<button class="btn btn-primary">Skapa rapport</button>
</div>
