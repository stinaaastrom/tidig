<script lang="ts">
	import { X } from 'phosphor-svelte';
	import SearchBox from '$lib/components/tasks/UserSearch.svelte';
	import { invalidateAll } from '$app/navigation';
	import type { UserView } from '$lib/api';
	import UserIcon from '$lib/components/users/UserIcon.svelte';

	let { data } = $props();

	let admin = $derived(data.session.role === 'Admin');

	function getEmail(user: UserView) {
		return `${user.liuId.split(' ').join('.').toLowerCase()}@liu.se`;
	}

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
	}
</script>

<!-- Users assigned to task -->
<div class="flex flex-col sm:flex-col sm:justify-between">
	<h2 class="mb-2 text-2xl">Personer och Grupper</h2>
	{#if admin}
		<SearchBox onselect={(user) => addUser(user)} taskId={data.taskId} />
	{/if}
</div>
<ul class="list bg-base-100 rounded-box mt-6 w-full">
	{#each data.users as user (user.id)}
		<!-- <a href={`/profile?user=${user.liuId}`}> -->
		<li class="list-row items-center">
			<a href="/profile?user={user.liuId}" class="list-col-grow group flex items-center gap-2">
				<UserIcon liuId={user.liuId} />
				<div class="group-hover:link">
					<div>{user.liuId}</div>
					<div class="text-xs font-semibold opacity-60">{getEmail(user)}</div>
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
		<!-- </a> -->
	{:else}
		<!-- If the list contains 0 elements -->
		<li class="list-row">Inga tillagda användare</li>
	{/each}
</ul>
