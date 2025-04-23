<script lang="ts">
	import TaskCard from './TaskCard.svelte';
	import type { TaskView } from '$lib/api';
	import Pagination from './Pagination.svelte';

	interface Props {
		tasks: TaskView[];
		totalPages: number;
		routePrefix: string;
	}

	let { tasks, totalPages, routePrefix }: Props = $props();
</script>

<div class="flex w-full flex-col gap-4 sm:hidden">
	{#each tasks as task (task.id)}
		<TaskCard {task} {routePrefix} />
	{/each}
	<Pagination {totalPages} />
</div>
