<script lang="ts">
	import type { UserView } from '$lib/api';
	import { Combobox } from 'bits-ui';
	import { MagnifyingGlass } from 'phosphor-svelte';
	import UserIcon from '../users/UserIcon.svelte';

	const MIN_WAIT = 500;

	type Props = {
		open?: boolean;
		onselect?: (member: UserView) => Promise<void>;
		taskId?: string;
		placeholder?: string;
		clearOnSelect?: boolean;
	};

	let {
		onselect = async () => {},
		open = $bindable(false),
		taskId,
		placeholder = 'Lägg till användare',
		clearOnSelect = true
	}: Props = $props();

	let searchValue = $state('');
	let value = $state('');
	let fetching = $state(fetchUsers());
	// Used to hide the loading spinner when the input is empty
	let fetchCount = $state(0);
	let ref = $state<HTMLInputElement>(null!);
	let updating = $state(false);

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

	const show = () => {
		open = true;
		fetching = fetchUsers();
	};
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
		updating = true;
		await onselect(user);
		updating = false;
		if (clearOnSelect) {
			ref.value = '';
		}
		show();
	}}
>
	<div class="relative w-full">
		<Combobox.Input
			bind:ref
			class="input w-full pl-8 text-xs sm:text-sm"
			{placeholder}
			aria-label={placeholder}
			oninput={handleInput}
			autocomplete="off"
			onfocus={show}
		/>
		{#if updating}
			<span class="loading loading-spinner loading-xs absolute top-1/2 left-2 z-10 -translate-y-1/2"
			></span>
		{:else}
			{#await Promise.all([fetching, new Promise((resolve) => setTimeout(resolve, MIN_WAIT))])}
				{#if fetchCount > 1}
					<span
						class="loading loading-spinner loading-xs absolute top-1/2 left-2 z-10 -translate-y-1/2"
					></span>
				{/if}
			{:then}
				<Combobox.Trigger onclick={show} class="absolute top-2 left-2 z-10">
					<MagnifyingGlass size="16" />
				</Combobox.Trigger>
			{/await}
		{/if}
	</div>
	<Combobox.Portal>
		<Combobox.Content
			class="card border-base-300 bg-base-100 relative z-20 w-[var(--bits-combobox-anchor-width)] min-w-[var(--bits-combobox-anchor-width)] border p-2 text-sm select-none"
		>
			{#await fetching then users}
				{#each users as user (user.id)}
					<Combobox.Item
						value={String(user.id)}
						label={user.name}
						class="data-highlighted:bg-base-200 flex items-center gap-2 rounded-md p-2"
					>
						<!-- {user.liuId} -->
						<UserIcon {user} />
						<div class="group-hover:link">
							<div>{user.name} ({user.liuId})</div>
							<div class="text-xs font-semibold opacity-60">{user.email}</div>
						</div>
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
