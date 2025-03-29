<script lang="ts">
	import { userSelectSchema, type User } from '$lib/db/schema';
	import { Combobox } from 'bits-ui';
	import { CaretUpDown } from 'phosphor-svelte';
	import { onMount } from 'svelte';
	import { z } from 'zod';

	type Props = {
		open?: boolean;
		onselect?: (user: User) => void;
		ignorelist?: string[];
	};

	let { onselect = () => {}, open = $bindable(false), ignorelist = [] }: Props = $props();

	let searchValue = $state('');
	// let value = $state([]);
	let value = $state('');
	let fetching = $state() as Promise<User[]>;

	let users: User[] = [];

	onMount(() => {
		fetching = fetchUsers();
	});

	async function fetchUsers() {
		const response = await fetch(`/api/users?search=${searchValue}`, {
			method: 'GET',
			headers: {
				'content-type': 'application/json'
			}
		});

		users = z.array(userSelectSchema).parse(await response.json());
		return users;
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
	onValueChange={(userId) => {
		const user = users.find((user) => userId == user.id);
		if (!user) return;
		onselect(user);
	}}
>
	<div class="relative">
		<Combobox.Input
			class="input"
			placeholder="Lägg till användare"
			aria-label="Lägg till användare"
			oninput={handleInput}
			autocomplete="off"
		/>
		<Combobox.Trigger class="absolute top-2 right-2">
			<CaretUpDown size="16" />
		</Combobox.Trigger>
	</div>
	<Combobox.Portal>
		<Combobox.Content
			class="card bg-base-100 relative w-[var(--bits-combobox-anchor-width)] min-w-[var(--bits-combobox-anchor-width)] p-2 text-sm select-none"
		>
			{#await fetching then users}
				{#each users.filter((user) => !ignorelist.includes(user.id)) as user (user.id)}
					<Combobox.Item
						value={user.id}
						label={user.name}
						class="data-highlighted:bg-base-200 rounded-md p-2"
					>
						{user.name}
					</Combobox.Item>
				{:else}
					<span> Inga personer hittades </span>
				{/each}
			{:catch error}
				<span>Fel: {error.message}</span>
			{/await}
		</Combobox.Content>
	</Combobox.Portal>
</Combobox.Root>
