<script lang="ts">
	import { Plus } from 'phosphor-svelte';
	import Uppgift from '$lib/components/tasks/Task.svelte';

	let { tasks } = $props();
</script>

<div class="flex flex-col gap-4">
	<h1 class="text-2xl font-bold">Uppgifter</h1>
	<div class="bg-base-200 rounded-box flex items-center justify-between p-4 font-medium">
		<button class="btn btn-primary"> Skapa ny </button>
	</div>
	<div class="flex flex-col gap-4">
		{#each tasks as task (task.name)}
			<Uppgift {task} />
		{/each}
	</div>
</div>
