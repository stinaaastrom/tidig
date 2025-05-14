<script lang="ts">
	import type { TaskView } from '$lib/api';
	import type { CalendarDate } from '@internationalized/date';
	import { Combobox } from 'bits-ui';
	import { MagnifyingGlass } from 'phosphor-svelte';

	const MIN_WAIT_MS = 300;

	type Props = {
		open?: boolean;
		onselect?: (task: TaskView) => Promise<void>;
		selectedTaskIds?: string[]; // list containing selected tasks
		currentDate?: CalendarDate;
		placeholder?: string;
		clearOnSelect?: boolean;
	};

	let {
		onselect = async () => {},
		open = $bindable(false),
		selectedTaskIds = [],
		currentDate,
		placeholder = 'Sök uppgift',
		clearOnSelect = true
	}: Props = $props();

	let searchValue = $state('');
	let value = $state('');
	let fetching = $state(fetchTasks());
	// Used to hide the loading spinner when the input is empty
	let fetchCount = $state(0);
	let favoriteCount = $state(0);
	let taskCount = $state(0);
	let ref = $state<HTMLInputElement>(null!);

	let autofocus = $state(false);

	let tasks: TaskView[] = [];

	// TODO: debounce
	async function fetchTasks() {
		const path = currentDate ? `/api/times/taskSearch` : '/api/tasks';
		let query = `search=${searchValue}`;
		if (currentDate) {
			query += `&year=${currentDate.year}&month=${currentDate.month}`;
		}
		const response = await fetch(`${path}?${query}`, {
			method: 'GET'
		});

		const res = await response.json();
		if (res.items) {
			tasks = res.items;
		} else {
			tasks = res;
		}

		tasks = tasks
			.filter((t) => !selectedTaskIds.includes(t.id))
			.sort((a, b) => {
				if (a.isFavourite && !b.isFavourite) return -1;
				if (!a.isFavourite && b.isFavourite) return 1;
				return a.name.localeCompare(b.name);
			});
		favoriteCount = tasks.filter((task) => task.isFavourite).length;
		taskCount = tasks.length;
		fetchCount++;
		return tasks;
	}

	async function handleInput(e: Event & { currentTarget: HTMLInputElement }) {
		searchValue = e.currentTarget.value;
		fetching = fetchTasks();
	}

	const show = () => {
		open = true;
		fetching = fetchTasks();
	};
</script>

<Combobox.Root
	loop={true}
	type="single"
	bind:open
	bind:value
	allowDeselect={true}
	onOpenChange={() => (searchValue = '')}
	onValueChange={async (taskId) => {
		const task = tasks.find((task) => taskId === task.id);
		if (!task) return;
		autofocus = true;
		await onselect(task);
		if (clearOnSelect) {
			ref.value = '';
		}
		show();
		autofocus = false;
	}}
>
	<div class="relative">
		<Combobox.Input
			bind:ref
			class="input w-full pl-8 text-xs sm:text-sm"
			{placeholder}
			aria-label={placeholder}
			oninput={handleInput}
			autocomplete="off"
			onfocus={show}
			autofocus={autofocus ?? undefined}
		/>
		<Combobox.Trigger onclick={show} class="absolute left-2 top-2 z-10">
			<MagnifyingGlass size="16" />
		</Combobox.Trigger>
		{#await Promise.all([fetching, new Promise((resolve) => setTimeout(resolve, MIN_WAIT_MS))])}
			{#if fetchCount > 1}
				<span
					class="loading loading-spinner loading-sm absolute right-2 top-1/2 z-10 -translate-y-1/2"
				></span>
			{/if}
		{/await}
	</div>
	<Combobox.Portal>
		<Combobox.Content
			class="card bg-base-100 relative z-40 w-40 min-w-[var(--bits-combobox-anchor-width)] select-none p-2 text-xs shadow-2xl sm:w-[var(--bits-combobox-anchor-width)]"
		>
			{#await fetching then tasks}
				{#if taskCount === 0}
					<span class="bg-base-200 rounded-md p-1 text-xs sm:p-2 sm:text-sm">
						Inga uppgifter hittades
					</span>
				{:else}
					<Combobox.Group>
						{#if favoriteCount > 0}
							<Combobox.GroupHeading class="text-base-content/55 p-1"
								>Favoriter</Combobox.GroupHeading
							>
						{/if}
						{#each tasks as task, i (task.id)}
							{#if i === favoriteCount}
								<Combobox.GroupHeading class="text-base-content/55 p-1"
									>Uppgifter</Combobox.GroupHeading
								>
							{/if}

							<Combobox.Item
								value={task.id}
								label={task.name}
								class="data-highlighted:bg-base-200 rounded-md py-4 text-xs sm:p-2 sm:py-2 sm:text-sm"
							>
								<div class="flex items-center justify-between px-2 sm:px-0 sm:pl-0">
									<p>{task.name}</p>
									{#if i < favoriteCount}
										<div class="mask mask-star-2 bg-base-content/30 h-3 w-3"></div>
									{/if}
								</div>
							</Combobox.Item>
						{/each}
					</Combobox.Group>
				{/if}
			{:catch error}
				<span>Fel: {error.message}</span>
			{/await}
		</Combobox.Content>
	</Combobox.Portal>
</Combobox.Root>
