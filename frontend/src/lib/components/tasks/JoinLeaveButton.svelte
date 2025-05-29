<script lang="ts">
	import { enhance } from '$app/forms';
	import type { TaskView } from '$lib/api';
	import { UserMinus, UserPlus } from 'phosphor-svelte';

	type Props = {
		task: TaskView;
	};

	let { task }: Props = $props();
</script>

<form method="POST" action="/tasks/{task.id}/users?/{task.isMember ? 'remove' : 'add'}" use:enhance>
	<button
		class={['btn btn-sm flex w-22 justify-between', task.isMember ? 'btn-info' : 'btn-success']}
		type="submit"
	>
		{#if task.isMember}
			Lämna
			<UserMinus size="16" />
		{:else}
			Gå med
			<UserPlus size="16" />
		{/if}
	</button>
</form>
