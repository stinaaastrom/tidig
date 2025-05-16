<script lang="ts">
	import { UserPlus, UserMinus, X } from 'phosphor-svelte';
	import SearchBox from '$lib/components/tasks/UserSearch.svelte';
	import { invalidateAll } from '$app/navigation';
	import type { UserView } from '$lib/api';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import { toast } from 'svelte-sonner';
	import { enhance } from '$app/forms';

	let { data } = $props();

	let admin = $derived(data.session.role === 'Admin');

	async function addUser(user: UserView) {
		// POST to  /api/task/{taskId}/addUser
		await fetch(`/api/task/${data.taskId}/addUser`, {
			method: 'POST',
			body: JSON.stringify({ userId: user.liuId }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		await invalidateAll();
		toast.success(`Användaren ${user.name} (${user.liuId}) har lagts till`);
	}

	async function removeUser(user: UserView) {
		// POST to  /api/task/{taskId}/removeUser
		await fetch(`/api/task/${data.taskId}/removeUser`, {
			method: 'POST',
			body: JSON.stringify({ userId: user.liuId }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		await invalidateAll();
		toast.success(`Användare ${user.name} (${user.liuId}) borttagen`);
	}
</script>

<svelte:head>
	<title>Uppgift - {data.task.name} - Användare</title>
</svelte:head>

<!-- Users assigned to task -->
<div class="flex flex-col sm:flex-col sm:justify-between">
	<div class="flex w-full justify-between gap-2">
		<h2 class="mb-2 text-2xl">Personer och Grupper</h2>

		{#if data.task.isMember}
			<form method="POST" action="?/remove" use:enhance>
				<button class="btn btn-error btn-md flex" type="submit">
					<p>Lämna</p>
					<UserMinus size="24" />
				</button>
			</form>
		{:else}
			<form method="POST" action="?/add" use:enhance>
				<button class="btn btn-primary btn-md flex" type="submit">
					<p>Gå med</p>
					<UserPlus size="24" />
				</button>
			</form>
		{/if}
	</div>
	{#if admin}
		<SearchBox
			onselect={async (user) => {
				await addUser(user);
			}}
			taskId={data.taskId}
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
				<button
					type="button"
					class="btn btn-error btn-square btn-sm"
					onclick={() => removeUser(user)}
				>
					<X size="16" />
				</button>
			{/if}
		</li>
	{:else}
		<!-- If the list contains 0 elements -->
		<li class="list-row">Inga tillagda användare</li>
	{/each}
</ul>
