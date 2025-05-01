<script lang="ts">
	import type { TaskMonthView, TaskView } from '$lib/api';
	import { Combobox } from 'bits-ui';
	import { MagnifyingGlass } from 'phosphor-svelte';

	const MIN_WAIT = 500;

	type Props = {
		open?: boolean;
		onselect?: (task: TaskView) => void;
		selectedTasks?: string[]; // list containing selected tasks
	};

	let { onselect = () => {}, open = $bindable(false), selectedTasks = [] }: Props = $props();

	let searchValue = $state('');
	let value = $state('');
	let fetching = $state() as Promise<TaskView[]>;
	// Used to hide the loading spinner when the input is empty
	let fetchCount = $state(0);
	let favoriteCount = $state(0);
	let normalTaskCount = $state(0);

	let tasks: TaskView[] = [];

	// TODO: debounce
	async function fetchTasks() {
		const response = await fetch(`/api/tasks?search=${searchValue}`, {
			method: 'GET'
		});

		tasks = (await response.json()).items;
		tasks = tasks.filter((t) => !selectedTasks.includes(t.id)); // reomve tasks that is already visible for user
		favoriteCount = tasks.filter((task) => task.isFavourite).length;
		normalTaskCount = tasks.length - favoriteCount;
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
	allowDeselect={true}
	onOpenChange={() => (searchValue = '')}
	onValueChange={(taskId) => {
		const task = tasks.find((task) => taskId === task.id);
		if (!task) return;
		onselect(task);
	}}
>
	<div class="relative">
		<Combobox.Input
			class="input w-full pl-8 text-xs sm:text-base"
			placeholder="Sök uppgift"
			aria-label="Sök uppgift"
			oninput={handleInput}
			autocomplete="off"
		/>
		<Combobox.Trigger class="absolute top-2 left-2">
			<MagnifyingGlass size="16" />
		</Combobox.Trigger>
		{#await Promise.all([fetching, new Promise((resolve) => setTimeout(resolve, MIN_WAIT))])}
			{#if fetchCount > 0}
				<span class="loading loading-spinner loading-sm absolute top-1/2 right-2 -translate-y-1/2"
				></span>
			{/if}
		{/await}
	</div>
	<Combobox.Portal>
		<Combobox.Content
			class="card bg-base-100 relative z-20 w-40 min-w-[var(--bits-combobox-anchor-width)] p-2 text-sm shadow-2xl select-none sm:w-[var(--bits-combobox-anchor-width)]"
		>
			{#await fetching then tasks}
				{#if favoriteCount > 0}
					<Combobox.Group>
						<Combobox.GroupHeading class="text-base-content/55 p-1">Favoriter</Combobox.GroupHeading
						>
						{#each tasks as task, i (task.id)}
							{#if i < favoriteCount}
								<Combobox.Item
									value={task.id}
									label={task.name}
									class="data-highlighted:bg-base-200 rounded-md text-xs sm:p-2 sm:text-sm"
								>
									<div class="flex items-center gap-1 text-center">
										<div class="mask mask-star-2 bg-base-content/30 h-3 w-3"></div>
										<p class="p-0 text-center">{task.name}</p>
									</div>
								</Combobox.Item>
							{/if}
						{/each}
					</Combobox.Group>
				{/if}
				{#if normalTaskCount > 0}
					<Combobox.Group>
						<Combobox.GroupHeading class="text-base-content/55 p-1">Uppgifter</Combobox.GroupHeading
						>
						{#each tasks as task, i (task.id)}
							{#if i >= favoriteCount}
								<Combobox.Item
									value={task.id}
									label={task.name}
									class="data-highlighted:bg-base-200 rounded-md p-1 text-xs sm:p-2 sm:text-sm"
								>
									<p class="pl-4">{task.name}</p>
								</Combobox.Item>
							{/if}
						{/each}
					</Combobox.Group>
				{/if}
				{#if normalTaskCount == 0 && favoriteCount == 0}
					<span class="bg-base-200 rounded-md p-1 text-xs sm:p-2 sm:text-sm">
						Inga uppgifter hittades
					</span>
				{/if}
			{:catch error}
				<span>Fel: {error.message}</span>
			{/await}
		</Combobox.Content>
	</Combobox.Portal>
</Combobox.Root>
