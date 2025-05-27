<script lang="ts">
	import type { TaskView } from '$lib/api';
	import { Combobox } from 'bits-ui';
	import { MagnifyingGlass } from 'phosphor-svelte';

	type Props = {
		open?: boolean;
		onselect?: (task: TaskView) => Promise<void>;
		fetchTasks: (search: string) => Promise<TaskView[]>;
		placeholder?: string;
		clearOnSelect?: boolean;
	};

	let {
		onselect = async () => {},
		open = $bindable(false),
		fetchTasks,
		placeholder = 'Sök uppgift',
		clearOnSelect = true
	}: Props = $props();

	let tasks: TaskView[] = [];

	let search = $state('');
	let fetching = $state() as Promise<TaskView[]>;

	let ref = $state<HTMLInputElement>(null!);

	// TODO: debounce
	async function updateTasks() {
		tasks = await fetchTasks(search);
		return tasks;
	}

	async function handleInput(e: Event & { currentTarget: HTMLInputElement }) {
		search = e.currentTarget.value;
		fetching = updateTasks();
	}

	const show = () => {
		open = true;
		fetching = updateTasks();
	};
</script>

<Combobox.Root
	loop={true}
	type="single"
	bind:open
	allowDeselect={true}
	onOpenChange={() => (search = '')}
	onValueChange={async (taskId) => {
		const task = tasks.find((task) => taskId === task.id);
		if (!task) return;
		await onselect(task);
		if (clearOnSelect) {
			ref.value = '';
		}
		show();
		ref.focus();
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
		/>
		<Combobox.Trigger onclick={show} class="absolute left-2 top-2 z-10">
			<MagnifyingGlass size="16" />
		</Combobox.Trigger>
		{#await fetching}
			<span
				class="loading loading-spinner loading-sm absolute right-2 top-1/2 z-10 -translate-y-1/2"
			></span>
		{/await}
	</div>
	<Combobox.Portal>
		<Combobox.Content
			class="card bg-base-100 relative z-40 w-40 min-w-[var(--bits-combobox-anchor-width)] select-none p-2 text-xs shadow-2xl sm:w-[var(--bits-combobox-anchor-width)]"
		>
			{#await fetching then tasks}
				{@const favoriteCount = tasks.filter((task) => task.isFavourite).length}
				{@const nonArchivedCount =
					tasks.length - tasks.filter((task) => task.status === 'Archived').length}
				{@const nonFavoriteNonArchivedCount = tasks.filter(
					(task) => !task.isFavourite && task.status !== 'Archived'
				).length}
				{@const archivedCount = tasks.filter((task) => task.status === 'Archived').length}

				{#if tasks.length === 0}
					<span class="bg-base-200 rounded-md p-1 text-xs sm:p-2 sm:text-sm">
						Inga uppgifter hittades
					</span>
				{:else}
					<Combobox.Group>
						{#each tasks as task, index (task.id)}
							{#if index === 0 && task.isFavourite && favoriteCount > 0}
								<Combobox.GroupHeading class="text-base-content/55 pt-1"
									>Favoriter</Combobox.GroupHeading
								>
							{:else if index === favoriteCount && !task.isFavourite && task.status !== 'Archived' && nonFavoriteNonArchivedCount > 0}
								<Combobox.GroupHeading class="text-base-content/55 pt-1"
									>Uppgifter</Combobox.GroupHeading
								>
							{:else if index === nonArchivedCount && task.status === 'Archived' && archivedCount > 0}
								<Combobox.GroupHeading class="text-base-content/55 pt-1"
									>Arkiverade</Combobox.GroupHeading
								>
							{/if}

							<!-- class="data-highlighted:bg-base-200 rounded-md py-4 text-xs sm:p-2 sm:py-2 sm:text-sm" -->
							<Combobox.Item
								value={task.id}
								label={task.name}
								class={[
									'data-highlighted:bg-base-200 rounded-md py-4 text-xs sm:p-2 sm:py-2 sm:text-sm',
									task.status === 'Archived' && 'text-base-content/70'
								]}
							>
								<div class="flex items-center justify-between px-2 sm:px-0 sm:pl-0">
									{task.name}
									{#if task.isFavourite}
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
