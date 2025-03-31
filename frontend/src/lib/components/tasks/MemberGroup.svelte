<script lang="ts">
	import type { User } from '$lib/db/schema';
	import { getColor, getInitials } from './placeholderUser';

	type Props = {
		users: User[];
	};

	let { users }: Props = $props();
</script>

<div class="avatar-group -space-x-4">
	{#each users.slice(0, users.length <= 4 ? 4 : 3) as user (user.id)}
		<div class="avatar avatar-placeholder">
			<div class="{getColor(user)} w-8 rounded-full">
				<span class="text-xs">{getInitials(user)}</span>
			</div>
		</div>
	{/each}
	{#if users.length > 4}
		<div class="avatar avatar-placeholder">
			<div class="bg-neutral text-neutral-content w-8 text-sm">
				<span>+{users.length - 3}</span>
			</div>
		</div>
	{/if}
</div>
