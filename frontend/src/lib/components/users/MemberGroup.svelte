<script lang="ts">
	import type { UserView } from '$lib/api';
	import UserIcon from './UserIcon.svelte';

	type Props = {
		users: UserView[];
	};

	let { users }: Props = $props();
</script>

<div class="avatar-group -space-x-4">
	{#each users.slice(0, users.length <= 4 ? 4 : 3) as user (user.id)}
		<UserIcon liuId={user.liuId} iconSize="w-8 h-8" textSize="text-sm" />
	{/each}
	{#if users.length > 4}
		<div class="avatar avatar-placeholder">
			<div class="bg-neutral text-neutral-content w-8 text-sm">
				<span>+{users.length - 3}</span>
			</div>
		</div>
	{/if}
</div>
