<script lang="ts">
	import TaskListHeader from '$lib/components/tasks/TaskListHeader.svelte';
	import SmallTaskList from '$lib/components/tasks/SmallTaskList.svelte';
	import BigTaskList from '$lib/components/tasks/BigTaskList.svelte';
	import { Info } from 'phosphor-svelte';
	import type { TaskView } from '$lib/api';

	type Props = {
		data: {
			liuId: string;
			tasks: TaskView[];
			totalPages: number;
		};
	};

	let { data }: Props = $props();
</script>

<svelte:head>
	<title>Uppgifter</title>
</svelte:head>

<div class="flex h-full flex-col items-center gap-10 sm:gap-20">
	<!-- Header for the tasks page -->
	<div class="flex w-full flex-row gap-4">
		<h1 class="text-2xl font-bold">Uppgifter</h1>
		<div
			class="tooltip tooltip-bottom"
			data-tip="För att sortera uppgifter kan du klicka på kolumnnamnen i tabellen. Klicka på stjärnorna för att favorisera en uppgift."
		>
			<Info size="32" />
		</div>
	</div>

	<!-- Task list -->
	<div class="flex h-full w-full flex-col gap-4">
		<TaskListHeader />
		<div class="flex h-full flex-col items-center justify-between">
			<!-- Checking if there are tasks to display -->
			{#if data.tasks.length > 0}
				<!-- Small screen task list -->
				<SmallTaskList {...data} routePrefix="tasks" />

				<!-- Big screen task list -->
				<BigTaskList {...data} routePrefix="tasks" />
			{:else}
				<!-- No tasks found -->
				<div class="text-base-content mt-8 text-center text-lg opacity-60">
					Inga uppgifter hittades.
				</div>
			{/if}
		</div>
	</div>
</div>
