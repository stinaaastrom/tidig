<script lang="ts">
	import { X } from 'phosphor-svelte';
	import SearchBox from '../SearchBox.svelte';
	import { invalidateAll } from '$app/navigation';
	import type { UserView } from '$lib/api';
	import { getColor, getEmail, getInitials } from '$lib/components/tasks/placeholderUser';

	let { data } = $props();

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
	<SearchBox onselect={(user) => addUser(user)} />
</div>
<ul class="list bg-base-100 rounded-box mt-6 w-full">
	{#each data.users as user (user.id)}
		<li class="list-row items-center">
			<div class="avatar avatar-placeholder">
				<div class="{getColor(user)} size-10 rounded-full">
					<span class="text-lg">{getInitials(user)}</span>
				</div>
			</div>
			<div class="list-col-grow">
				<div>{user.liuId}</div>
				<div class="text-xs font-semibold opacity-60">{getEmail(user)}</div>
			</div>
			<button
				type="button"
				class="btn btn-error btn-square btn-sm"
				onclick={() => removeUser(user)}
			>
				<X size="16" />
			</button>
		</li>
	{:else}
		<!-- If the list contains 0 elements -->
		<li class="list-row">Inga tillagda användare</li>
	{/each}
</ul>
