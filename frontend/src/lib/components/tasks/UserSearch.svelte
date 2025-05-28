<script lang="ts">
	// https://bits-ui.com/docs/components/combobox
	import type { UserView } from '$lib/api';
	import UserIcon from '../users/UserIcon.svelte';
	import { Combobox } from 'bits-ui';
	import { MagnifyingGlass } from 'phosphor-svelte';

	type Props = {
		open?: boolean;
		onselect?: (member: UserView) => Promise<void>;
		fetchUsers: (search: string) => Promise<UserView[]>;
		placeholder?: string;
		clearOnSelect?: boolean;
	};

	let {
		onselect = async () => {},
		open = $bindable(false),
		fetchUsers,
		placeholder = 'Lägg till användare',
		clearOnSelect = true
	}: Props = $props();

	let search = $state('');
	let fetching = $state(updateUsers());
	let ref = $state<HTMLInputElement>(null!);

	let members: UserView[] = [];

	// TODO: debounce
	async function updateUsers() {
		members = await fetchUsers(search);
		return members;
	}

	async function handleInput(e: Event & { currentTarget: HTMLInputElement }) {
		search = e.currentTarget.value;
		fetching = updateUsers();
	}

	const show = () => {
		open = true;
		fetching = updateUsers();
	};
</script>

<Combobox.Root
	loop={true}
	type="single"
	bind:open
	allowDeselect={false}
	onOpenChange={() => (search = '')}
	onValueChange={async (userId) => {
		const user = members.find((user) => userId === user.id);
		if (!user) return;
		await onselect(user);
		if (clearOnSelect) {
			ref.value = '';
		}
		show();
		ref.focus();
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
		<Combobox.Trigger onclick={show} class="absolute top-2 left-2 z-10">
			<MagnifyingGlass size="16" />
		</Combobox.Trigger>
		{#await fetching}
			<span
				class="loading loading-spinner loading-sm absolute top-1/2 right-2 z-10 -translate-y-1/2"
			></span>
		{/await}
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
