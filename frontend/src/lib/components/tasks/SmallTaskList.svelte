<script>
	import TaskCard from './TaskCard.svelte';

	let { tasks } = $props();
</script>

<div class="flex w-full flex-col gap-4 sm:hidden">
	{#each tasks as task (task.id)}
		<TaskCard {task} />
	{/each}
</div>
