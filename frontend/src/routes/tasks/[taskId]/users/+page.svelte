<script lang="ts">
	import { enhance } from '$app/forms';
	import { deserialize } from '$app/forms';
	import { invalidateAll } from '$app/navigation';
	import { type UserView, schemas } from '$lib/api';
	import UserSearch from '$lib/components/tasks/UserSearch.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import type { ActionResult } from '@sveltejs/kit';
	import { UserMinus, UserPlus, X } from 'phosphor-svelte';
	import { toast } from 'svelte-sonner';

	let { data } = $props();

	let admin = $derived(data.session.role === 'Admin');

	// Manually post the form data to add a user.
	// https://svelte.dev/docs/kit/form-actions#Progressive-enhancement-Custom-event-listener
	const addUser = async (user: UserView) => {
		const data = new FormData();
		data.append('userId', user.id);
		const response = await fetch('?/add', {
			method: 'POST',
			body: data
		});
		const result: ActionResult = deserialize(await response.text());

		if (result.type === 'success') {
			toast.success(`Användare ${user.name} (${user.liuId}) har lagts till.`);
			// Update the UI with new data for task
			await invalidateAll();
		} else {
			toast.error(`FEL. Kunde inte lägga till användare ${user.name} (${user.liuId}).`);
		}
	};
</script>

<svelte:head>
	<title>Uppgift - {data.task.name} - Användare</title>
</svelte:head>

<!-- Users assigned to task -->
<div class="flex flex-col sm:flex-col sm:justify-between">
	<div class="flex w-full justify-between gap-2">
		<h2 class="mb-2 text-2xl">Personer och Grupper</h2>
		<form method="POST" action="?/{data.task.isMember ? 'remove' : 'add'}" use:enhance>
			<button
				class={['btn btn-sm flex font-mono', data.task.isMember ? 'btn-info' : 'btn-success']}
				type="submit"
			>
				{#if data.task.isMember}
					Lämna&nbsp
					<UserMinus size="16" />
				{:else}
					Gå med
					<UserPlus size="16" />
				{/if}
			</button>
		</form>
	</div>
	{#if admin}
		<UserSearch
			onselect={addUser}
			fetchUsers={async (search) => {
				const response = await fetch(`/api/task/${data.task.id}/userSearch?search=${search}`);
				const users = await response.json();
				// Parse and validate the output using Zod schema
				return schemas.UserView.array().parse(users);
			}}
		/>
	{/if}
</div>
<ul class="list bg-base-100 rounded-box mt-6 w-full">
	{#each data.task.users as user (user.id)}
		<li class="list-row items-center">
			<a href="/user/{user.id}" class="list-col-grow group flex items-center gap-2">
				<UserIcon {user} />
				<div class="group-hover:link">
					<div>{user.name} ({user.liuId})</div>
					<div class="text-xs font-semibold opacity-60">{user.email}</div>
				</div>
			</a>
			{#if admin}
				<form method="POST" action="?/remove" use:enhance>
					<input type="hidden" name="userId" value={user.id} />
					<button type="submit" class="btn btn-error btn-square btn-sm">
						<X size="16" />
					</button>
				</form>
			{/if}
		</li>
	{:else}
		<!-- If the list contains 0 elements -->
		<li class="list-row">Inga användare tillagda</li>
	{/each}
</ul>
