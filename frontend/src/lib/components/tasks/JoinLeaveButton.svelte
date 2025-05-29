<script lang="ts">
	import { enhance } from '$app/forms';
	import type { TaskView } from '$lib/api';
	import { UserMinus, UserPlus } from 'phosphor-svelte';

	const MIN_WAIT_MS = 500; // Minimum wait time to simulate network request

	type Props = {
		task: TaskView;
	};

	let { task }: Props = $props();

	let isMember = $derived(task.isMember); // Derived state to track membership
	let submitting = $state(false);
</script>

<form
	method="POST"
	action="/tasks/{task.id}/users?/{isMember ? 'remove' : 'add'}"
	use:enhance={() => {
		const start = Date.now();

		submitting = true;
		return async ({ update }) => {
			// wait atleast 500ms to avoid flickering
			await new Promise((resolve) =>
				setTimeout(resolve, Math.max(MIN_WAIT_MS - (Date.now() - start), 0))
			);
			submitting = false;
			isMember = !isMember; // Eagerly update membership state
			update();
		};
	}}
>
	<button
		class={['btn btn-sm flex w-22 justify-between', isMember ? 'btn-info' : 'btn-success']}
		type="submit"
		disabled={submitting}
	>
		{#if submitting}
			Sparar <span class="loading loading-spinner loading-xs"></span>
		{:else if isMember}
			Lämna
			<UserMinus size="16" />
		{:else}
			Gå med
			<UserPlus size="16" />
		{/if}
	</button>
</form>
