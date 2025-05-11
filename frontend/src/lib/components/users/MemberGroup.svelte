<script lang="ts">
	import type { UserView } from '$lib/api';
	import UserIcon from './UserIcon.svelte';

	const MAX_USERS = 4;

	type Props = {
		users: UserView[];
	};

	let { users }: Props = $props();
</script>

<div class="avatar-group group justify-center -space-x-4">
	{#each users.slice(0, users.length <= MAX_USERS ? MAX_USERS : MAX_USERS - 1) as user, index (index)}
		<UserIcon liuId={user.liuId} class="group-hover:underline" />
	{:else}
		<UserIcon liuId="+" color="bg-neutral text-neutral-content" class="group-hover:underline" />
	{/each}
	{#if users.length > MAX_USERS}
		<UserIcon
			liuId="+{String(users.length - MAX_USERS - 1)}"
			color="bg-neutral text-neutral-content"
			class="group-hover:underline"
		/>
	{/if}
</div>
