<script lang="ts">
	import { Plus } from 'phosphor-svelte';
	import Uppgift from '$lib/components/tasks/Task.svelte';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<h1 class="text-2xl font-bold">Uppgifter</h1>
<div class="bg-base-200 rounded-box flex items-center justify-between p-4 font-medium">
	<span> Skapa ny </span>
	<a href="/tasks/new" class="btn btn-primary btn-lg btn-square">
		<Plus size="24" />
	</a>
</div>
<div class="flex flex-col gap-4">
	{#each data.tasks as task (task.name)}
		<Uppgift {task} />
	{/each}
</div>
