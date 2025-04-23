<script lang="ts">
	import { Info } from 'phosphor-svelte';
	import type { TaskView } from '$lib/api';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import SortMenu from '$lib/components/tasks/SortMenu.svelte';
	import SmallTaskList from '$lib/components/tasks/SmallTaskList.svelte';
	import BigTaskList from '$lib/components/tasks/BigTaskList.svelte';
	import Pagination from '$lib/components/tasks/Pagination.svelte';
	import ProfileDetails from '$lib/components/users/profile/ProfileDetails.svelte';

	type Props = {
		data: {
			liuId: string;
			tasks: TaskView[];
			totalPages: number;
		};
	};

	let { data }: Props = $props();
</script>

<div class="flex h-full flex-col items-center justify-between gap-10 sm:gap-30">
	<div class="flex h-full flex-col gap-4">
		<ProfileDetails liuId={data.liuId} />
		<div class=" flex flex-col justify-between gap-4 sm:flex-row sm:gap-0">
			<h1 class="text-2xl font-bold">{data.liuId}'s aktiva uppgifter:</h1>
			<div class="flex flex-row items-center justify-between gap-4">
				<SearchBar />
				<SortMenu />
				<div
					class="tooltip tooltip-bottom"
					data-tip="För att sortera uppgifter kan du klicka på kolumnnamnen i tabellen. Klicka på stjärnorna för att favorisera en uppgift."
				>
					<Info size="32" />
				</div>
			</div>
		</div>

		<div class="flex h-full w-full flex-col gap-4">
			<div class="flex h-full flex-col items-center justify-between">
				<!-- Checking if there are tasks to display -->
				{#if data.tasks.length > 0}
					<!-- Small screen task list -->
					<SmallTaskList tasks={data.tasks} />

					<!-- Big screen task list -->
					<BigTaskList tasks={data.tasks} />
				{:else}
					<!-- No tasks found -->
					<div class="text-base-content mt-8 text-center text-lg opacity-60">
						Inga uppgifter hittades.
					</div>
				{/if}
			</div>
		</div>
		<Pagination totalPages={data.totalPages} />
	</div>
</div>
