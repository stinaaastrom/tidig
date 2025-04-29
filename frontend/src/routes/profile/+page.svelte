<script lang="ts">
	import { Info, ArrowLeft } from 'phosphor-svelte';
	import type { TaskView } from '$lib/api';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import SortMenu from '$lib/components/tasks/SortMenu.svelte';
	import TaskList from '$lib/components/tasks/TaskList.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import ActiveCheckBox from '$lib/components/tasks/ActiveCheckBox.svelte';

	type Props = {
		data: {
			liuId: string;
			tasks: TaskView[];
			totalPages: number;
			filteredBy: string;
		};
	};

	let { data }: Props = $props();
</script>

<svelte:head>
	<title>Profil</title>
</svelte:head>

<button
	onclick={() => history.back()}
	class="flex cursor-pointer items-center gap-1 hover:underline"
>
	<ArrowLeft size="12" />
	Tillbaka
</button>

<div class="flex h-full w-full flex-col items-center gap-8">
	<!-- Profile details -->
	<div class="flex w-full flex-col items-center gap-4 p-10 sm:flex-row sm:items-start sm:gap-10">
		<div>
			<UserIcon liuId={data.liuId} class="size-30 text-7xl" />
		</div>
		<div class="flex w-full flex-col gap-5 text-2xl font-bold">
			<div class="flex gap-4">
				<h1>Profil</h1>
				<div
					class="tooltip tooltip-bottom"
					data-tip="För att sortera uppgifter kan du klicka på kolumnnamnen i tabellen. Klicka på stjärnorna för att favorisera en uppgift."
				>
					<Info size="32" />
				</div>
			</div>
			<div class=" flex items-center gap-10">
				<div class="flex flex-col gap-2 text-xl font-bold">
					<h1>Namn:</h1>
					<h1>LiuId:</h1>
				</div>
				<div class="flex flex-col gap-2 text-xl font-light">
					<h1>Namn?</h1>
					<h1>{data.liuId}</h1>
				</div>
			</div>
		</div>
	</div>

	<!-- Table description -->
	<div class="flex w-full flex-col gap-4">
		<h1 class="text-2xl font-bold">{data.liuId}s uppgifter:</h1>
		<!-- Small screen -->
		<div class="flex w-full flex-col justify-between gap-4 text-center sm:hidden">
			<div class="flex w-full flex-col justify-between gap-4">
				<SearchBar />
				<SortMenu {data} />
			</div>
		</div>

		<!-- Big screen -->
		<div class="hidden w-full flex-row items-center justify-between sm:flex">
			<div class="flex w-full flex-row justify-between">
				<SearchBar />
				<ActiveCheckBox {data} />
			</div>
		</div>
	</div>

	<div class="flex h-full w-full flex-col gap-4">
		<div class="flex h-full flex-col items-center justify-between">
			<!-- Checking if there are tasks to display -->
			{#if data.tasks.length > 0}
				<TaskList {data} />
			{:else}
				<!-- No tasks found -->
				<div class="text-base-content mt-8 text-center text-lg opacity-60">
					Inga uppgifter hittades.
				</div>
			{/if}
		</div>
	</div>
</div>
