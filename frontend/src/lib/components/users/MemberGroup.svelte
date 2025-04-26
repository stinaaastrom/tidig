<script lang="ts">
	import type { UserView } from '$lib/api';
	import UserIcon from './UserIcon.svelte';

	const MAX_USERS = 4;

	type Props = {
		users: UserView[];
	};

	let { users }: Props = $props();
</script>

<div class="avatar-group -space-x-4">
	{#each users.slice(0, users.length <= MAX_USERS ? MAX_USERS : MAX_USERS - 1) as user (user.id)}
		<UserIcon liuId={user.liuId} iconSize="w-8 h-8" textSize="text-sm" />
	{/each}
	{#if users.length > MAX_USERS}
		<div class="avatar avatar-placeholder">
			<div class="bg-neutral text-neutral-content w-8 text-sm">
				<span>+{users.length - MAX_USERS - 1}</span>
			</div>
		</div>
	{/if}
</div>
