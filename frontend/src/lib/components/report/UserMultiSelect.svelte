<script lang="ts">
	import type { UserView } from '$lib/api';
	import { Combobox } from 'bits-ui';
	import { MagnifyingGlass, Check } from 'phosphor-svelte';

	const MIN_WAIT = 500;

	type Props = {
		open?: boolean;
		selectedUsers?: UserView[];
		value?: string[];
		onselect?: (userIds: string[]) => void;
	};
	let {
		open = $bindable(false),
		selectedUsers = $bindable([]),
		value = $bindable([]),
		onselect = () => {}
	}: Props = $props();

	let searchValue = $state('');
	let fetching = $state() as Promise<UserView[]>;
	let fetchCount = $state(0);
	let users: UserView[] = [];
	let input = $state('');
	let customAnchor = $state<HTMLElement>(null!);

	const fetchTasks = async () => {
		const req = await fetch(`/api/users?search=${searchValue}`);
		users = (await req.json()).items;
		fetchCount++;
		return users;
	};

	const handleInput = (e: Event & { currentTarget: HTMLInputElement }) => {
		searchValue = e.currentTarget.value;
		fetching = fetchTasks();
	};

	const handleValueChange = async (ids: string[]) => {
		selectedUsers = ids
			.map((id) => users.find((t) => t.id === id) ?? selectedUsers.find((t) => t.id === id))
			.filter((t): t is UserView => !!t);
		searchValue = '';
		input = '';
		onselect(ids);
		fetching = fetchTasks();
	};

	const removeSelected = async (id: string) => {
		selectedUsers = selectedUsers.filter((t) => t.id !== id);
		value = value.filter((v) => v !== id);

		await handleValueChange(value);
	};
</script>

<div class="relative w-full">
	<Combobox.Root
		type="multiple"
		loop
		bind:open
		bind:value
		allowDeselect
		onOpenChange={() => (searchValue = '')}
		onValueChange={handleValueChange}
	>
		<!-- flexible, auto-height “input” box -->
		<div
			class="border-base-300 flex w-full flex-col flex-wrap justify-center gap-2 rounded-md border pr-2 pl-8 text-xs sm:text-base"
		>
			<Combobox.Input
				clearOnDeselect
				class="mt-1 min-w-[6rem] flex-1 bg-transparent text-xs focus:outline-none sm:text-sm"
				placeholder="Sök uppgift"
				aria-label="Sök uppgift"
				autocomplete="off"
				oninput={handleInput}
				onfocus={() => {
					fetching = fetchTasks();
					open = true;
				}}
			>
				{#snippet child({ props })}
					<input bind:value={input} {...props} />
				{/snippet}
			</Combobox.Input>
			<Combobox.Trigger class="absolute top-2 left-2 ">
				{#snippet child({ props })}
					<div bind:this={customAnchor} {...props}>
						<MagnifyingGlass size="16" />
					</div>
				{/snippet}
			</Combobox.Trigger>

			{#await Promise.all([fetching, new Promise((res) => setTimeout(res, MIN_WAIT))])}
				{#if fetchCount > 0}
					<span class="loading loading-spinner loading-sm absolute top-2 right-2"></span>
				{/if}
			{/await}
			<div class={['flex flex-wrap gap-1', selectedUsers.length > 0 && 'pb-2']}>
				{#each selectedUsers as user (user.id)}
					<button
						type="button"
						class="badge hover:bg-base-200 outline-base-300 flex cursor-pointer items-center gap-1 rounded-sm px-2 py-1 text-xs outline sm:text-sm"
						onclick={() => removeSelected(user.id)}
					>
						{user.name} ({user.liuId})<span class="ml-1 text-sm leading-none">x</span>
					</button>
				{/each}
			</div>
		</div>

		<Combobox.Portal>
			<Combobox.Content
				{customAnchor}
				class="card bg-base-100 relative left-36 z-20 w-72 p-2 text-sm shadow-2xl select-none"
			>
				<Combobox.Viewport class="p-1">
					{#await fetching then users}
						{#each users as user (user.id)}
							<Combobox.Item
								value={user.id}
								label={user.name}
								class="data-highlighted:bg-base-200 flex items-center rounded-md p-1 text-xs sm:p-2 sm:text-sm"
							>
								{#snippet children({ selected })}
									{user.name}({user.liuId}){#if selected}<Check class="ml-auto" />{/if}
								{/snippet}
							</Combobox.Item>
						{:else}
							<span class="rounded-md bg-base-200 p-1 text-xs sm:p-2 sm:text-sm"
								>Inga uppgifter hittades</span
							>
						{/each}
					{:catch e}
						<span>Fel: {e.message}</span>
					{/await}
				</Combobox.Viewport>
			</Combobox.Content>
		</Combobox.Portal>
	</Combobox.Root>
</div>
