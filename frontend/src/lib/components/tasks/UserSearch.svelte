<script lang="ts">
	import type { UserView } from '$lib/api';
	import { Combobox } from 'bits-ui';
	import { MagnifyingGlass } from 'phosphor-svelte';
	import { tick } from 'svelte';

	const MIN_WAIT = 500;

	type Props = {
		open?: boolean;
		onselect?: (member: UserView) => void;
		taskId?: string;
	};

	let { onselect = () => {}, open = $bindable(false), taskId }: Props = $props();

	let searchValue = $state('');
	let value = $state('');
	let fetching = $state(fetchUsers());
	// Used to hide the loading spinner when the input is empty
	let fetchCount = $state(0);
	let ref = $state<HTMLInputElement>(null!);

	let members: UserView[] = [];

	// TODO: debounce
	async function fetchUsers() {
		const path = taskId ? `/api/task/${taskId}/userSearch` : '/api/users';

		const response = await fetch(`${path}?search=${searchValue}`, {
			method: 'GET'
		});

		// users = z.array(userSelectSchema).parse(await response.json());
		// TODO: parse this
		members = await response.json();

		fetchCount++;
		return members;
	}

	async function handleInput(e: Event & { currentTarget: HTMLInputElement }) {
		searchValue = e.currentTarget.value;
		fetching = fetchUsers();
	}
</script>

<Combobox.Root
	loop={true}
	type="single"
	bind:open
	bind:value
	allowDeselect={false}
	onOpenChange={() => (searchValue = '')}
	onValueChange={async (userId) => {
		const user = members.find((user) => userId === user.id);
		if (!user) return;
		onselect(user);
		await tick();
		ref.value = '';
		fetching = fetchUsers();
		open = true;
	}}
>
	<div class="relative">
		<Combobox.Input
			bind:ref
			class="input w-full pl-8 text-xs sm:text-sm"
			placeholder="Lägg till användare"
			aria-label="Lägg till användare"
			oninput={handleInput}
			autocomplete="off"
			onfocus={() => (open = true)}
		/>
		<Combobox.Trigger onclick={() => (open = true)} class="absolute top-2 left-2 z-10">
			<MagnifyingGlass size="16" />
		</Combobox.Trigger>
		{#await Promise.all([fetching, new Promise((resolve) => setTimeout(resolve, MIN_WAIT))])}
			{#if fetchCount > 1}
				<span
					class="loading loading-spinner loading-sm absolute top-1/2 right-2 z-10 -translate-y-1/2"
				></span>
			{/if}
		{/await}
	</div>
	<Combobox.Portal>
		<Combobox.Content
			class="card bg-base-100 relative z-20 w-[var(--bits-combobox-anchor-width)] min-w-[var(--bits-combobox-anchor-width)] p-2 text-sm select-none"
		>
			{#await fetching then users}
				{#each users as user (user.id)}
					<Combobox.Item
						value={String(user.id)}
						label={user.liuId}
						class="data-highlighted:bg-base-200 rounded-md p-2"
					>
						{user.liuId}
					</Combobox.Item>
				{:else}
					<span class="rounded-md p-2 bg-base-200"> Inga personer hittades </span>
				{/each}
			{:catch error}
				<span>Fel: {error.message}</span>
			{/await}
		</Combobox.Content>
	</Combobox.Portal>
</Combobox.Root>
