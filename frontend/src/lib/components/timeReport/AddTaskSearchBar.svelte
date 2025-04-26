<script lang="ts">
	import type { TaskView } from '$lib/api';
	import { Combobox } from 'bits-ui';
	import { MagnifyingGlass } from 'phosphor-svelte';

	const MIN_WAIT = 500;

	type Props = {
		open?: boolean;
		onselect?: (task: TaskView) => void;
	};

	let { onselect = () => {}, open = $bindable(false) }: Props = $props();

	let searchValue = $state('');
	let value = $state('');
	let fetching = $state() as Promise<TaskView[]>;
	// Used to hide the loading spinner when the input is empty
	let fetchCount = $state(0);

	let tasks: TaskView[] = [];

	// TODO: debounce
	async function fetchTasks() {
		const response = await fetch(`/api/tasks?search=${searchValue}`, {
			method: 'GET'
		});

		tasks = (await response.json()).items;
		fetchCount++;
		return tasks;
	}

	async function handleInput(e: Event & { currentTarget: HTMLInputElement }) {
		searchValue = e.currentTarget.value;
		fetching = fetchTasks();
	}
</script>

<Combobox.Root
	loop={true}
	type="single"
	bind:open
	bind:value
	allowDeselect={false}
	onOpenChange={() => (searchValue = '')}
	onValueChange={(taskId) => {
		const task = tasks.find((task) => taskId === task.id);
		if (!task) return;
		onselect(task);
	}}
>
	<div class="relative">
		<Combobox.Input
			class="input w-full pl-8"
			placeholder="Lägg till uppgift"
			aria-label="Lägg till uppgift"
			oninput={handleInput}
			autocomplete="off"
		/>
		<Combobox.Trigger class="absolute left-2 top-2">
			<MagnifyingGlass size="16" />
		</Combobox.Trigger>
		{#await Promise.all([fetching, new Promise((resolve) => setTimeout(resolve, MIN_WAIT))])}
			{#if fetchCount > 0}
				<span class="loading loading-spinner loading-sm absolute right-2 top-1/2 -translate-y-1/2"
				></span>
			{/if}
		{/await}
	</div>
	<Combobox.Portal>
		<Combobox.Content
			class="card bg-base-100 relative z-20 w-[var(--bits-combobox-anchor-width)] min-w-[var(--bits-combobox-anchor-width)] select-none p-2 text-sm"
		>
			{#await fetching then tasks}
				{#each tasks as task (task.id)}
					<Combobox.Item
						value={task.id}
						label={task.name}
						class="data-highlighted:bg-base-200 rounded-md p-2"
					>
						{task.name}
					</Combobox.Item>
				{:else}
					<span class="rounded-md p-2 bg-base-200"> Inga uppgifter hittades </span>
				{/each}
			{:catch error}
				<span>Fel: {error.message}</span>
			{/await}
		</Combobox.Content>
	</Combobox.Portal>
</Combobox.Root>
