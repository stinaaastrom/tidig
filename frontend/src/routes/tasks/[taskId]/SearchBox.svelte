<script lang="ts">
	import { userSelectSchema, type User } from '$lib/db/schema';
	import { Combobox } from 'bits-ui';
	import { CaretUpDown } from 'phosphor-svelte';
	import { onMount } from 'svelte';
	import { z } from 'zod';

	type Props = {
		open?: boolean;
		onselect?: (user: User) => void;
	};

	let { onselect = () => {}, open = $bindable(false) }: Props = $props();

	let searchValue = $state('');
	let value = $state('');
	let users: User[] = [];
	let fetching = $state() as Promise<User[]>;
	let fetchingSwap = $state() as Promise<User[]>;

	onMount(() => {
		fetching = fetchUsers();
	});

	async function fetchUsers() {
		// await for 1 second
		await new Promise((resolve) => setTimeout(resolve, 1000));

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
		fetchingSwap = fetchUsers().then((data) => {
			fetching = fetchingSwap;
			return data;
		});
	}
</script>

<Combobox.Root
	type="single"
	bind:open
	bind:value
	onOpenChange={() => (searchValue = '')}
	onValueChange={(userId) => {
		const user = users.find((user) => user.id === userId);
		if (user) {
			onselect(user);
		}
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
				{#each users as user (user.id)}
					<Combobox.Item
						value={user.id}
						label={user.name}
						class="data-highlighted:bg-base-200 rounded-md p-2 "
					>
						{#snippet children({ selected })}
							{user.name}
							{selected ? '✅' : ''}
						{/snippet}
					</Combobox.Item>
				{:else}
					<span> No results found </span>
				{/each}
			{:catch error}
				<span>Error: {error.message}</span>
			{/await}
		</Combobox.Content>
	</Combobox.Portal>
</Combobox.Root>
