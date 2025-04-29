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
	let favoriteCount = $state(0);

	let tasks: TaskView[] = [];

	// TODO: debounce
	async function fetchTasks() {
		const response = await fetch(`/api/tasks?search=${searchValue}`, {
			method: 'GET'
		});

		tasks = (await response.json()).items;
		favoriteCount = tasks.filter(task => task.isFavourite).length;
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
						<Combobox.GroupHeading>Favoriter</Combobox.GroupHeading>
						{#each tasks as task, i (task.id)}
							{#if i < favoriteCount}
								<Combobox.Item
									value={task.id}
									label={task.name}
									class="data-highlighted:bg-base-200 rounded-md p-1 text-xs sm:p-2 sm:text-sm flex justify-between items-center text-center"
								>
									{task.name}
									<div class="rating items-center scale-60 pb-1">
										<input
											type="checkbox"
											name={`rating-${task}`}
											class="mask mask-star-2 checked:bg-primary"
											checked={true}
											aria-label="1 star"
										/>
									</div>
								</Combobox.Item>
							{/if}
						{:else}
						<span class="rounded-md bg-base-200 p-1 text-xs sm:p-2 sm:text-sm">
							Inga uppgifter hittades
						</span>
						{/each}
					</Combobox.Group>
				{/if}

				<Combobox.Group>
					<Combobox.GroupHeading>Uppgifter</Combobox.GroupHeading>
					{#each tasks as task, i (task.id)}
						{#if i >= favoriteCount}
							<Combobox.Item
								value={task.id}
								label={task.name}
								class="data-highlighted:bg-base-200 rounded-md p-1 text-xs sm:p-2 sm:text-sm"
							>
								{task.name}
							</Combobox.Item>
						{/if}
					{:else}
					<span class="rounded-md bg-base-200 p-1 text-xs sm:p-2 sm:text-sm">
						Inga uppgifter hittades
					</span>
					{/each}
				</Combobox.Group>
				
			{:catch error}
				<span>Fel: {error.message}</span>
			{/await}
		</Combobox.Content>
	</Combobox.Portal>
</Combobox.Root>
