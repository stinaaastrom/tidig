<script lang="ts">
	import { Info, ArrowLeft } from 'phosphor-svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import TaskList from '$lib/components/tasks/TaskList.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import FilterBox from '$lib/components/tasks/FilterBox.svelte';
	import SortSelect from '$lib/components/tasks/SortSelect.svelte';
	import FilterSelect from '$lib/components/tasks/FilterSelect.svelte';

	const DEFAULT_RATE = 100;
	const NEXT_RATE = 5;
	let { data } = $props();
	let employmentPercentage: number = $derived(data.profile.employmentPercentage);

	/* Update the users profile if employmentPercentage changes*/
	async function updateProfile() {
		await fetch('/api/profile', {
			method: 'PUT',
			headers: {
				'Content-Type': 'application/json'
			},
			body: JSON.stringify({
				id: data.profile.id,
				liuId: data.profile.liuId,
				name: data.profile.name,
				email: data.profile.email,
				employmentPercentage: employmentPercentage
			})
		});
	}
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
	<div class="flex w-full flex-col items-center gap-4 sm:p-8 sm:flex-row sm:items-start sm:gap-10">
		<div class="flex h-full items-center justify-center">
			<UserIcon user={data.profile} class="size-24 text-4xl" />
		</div>
		<div class="flex w-full flex-col gap-5 text-2xl font-bold">
			<div class="flex gap-4">
				<h1>Profil</h1>
				<div
					class="tooltip tooltip-bottom hidden sm:flex"
					data-tip="För att sortera uppgifter kan du klicka på kolumnnamnen i tabellen. Klicka på stjärnorna för att favorisera en uppgift."
				>
					<Info size="32" />
				</div>
			</div>
			<div class="flex items-center gap-10">
				<div class="flex flex-col w-full sm:w-auto gap-2 text-xl font-bold">
					<h1>Namn:</h1>
					<h1 class="sm:hidden text-xl font-light">{data.profile.name}</h1>
					<h1>LiuId:</h1>
					<h1 class="sm:hidden text-xl font-light">{data.liuId}</h1>
					<h1>Sysselsättningsgrad:</h1>
					<select
						class="sm:hidden select select-primary w-full justify-center"
						bind:value={employmentPercentage}
						onchange={() => updateProfile()}
					>
						{#each Array.from({ length: 20 }, (_, i) => DEFAULT_RATE - i * NEXT_RATE) as percent (percent)}
							<option selected={percent === employmentPercentage} value={percent}>{percent}%</option
							>
						{/each}
					</select>
				</div>
				<div class="hidden flex-col gap-2 text-xl font-light sm:flex">
					<h1>{data.profile.name}</h1>
					<h1>{data.liuId}</h1>
					<select
						class="select select-primary w-full justify-center"
						bind:value={employmentPercentage}
						onchange={() => updateProfile()}
					>
						{#each Array.from({ length: 20 }, (_, i) => DEFAULT_RATE - i * NEXT_RATE) as percent (percent)}
							<option selected={percent === employmentPercentage} value={percent}>{percent}%</option
							>
						{/each}
					</select>
				</div>
			</div>
		</div>
	</div>

	<!-- Table description -->
	<div class="flex w-full flex-col gap-4">
		<h1 class="text-2xl font-bold">{data.liuId}s uppgifter:</h1>
		<!-- Small screen -->
		<div class="flex w-full flex-col justify-between text-center sm:hidden">
			<SearchBar />
			<div class="">
				<FilterSelect />
				<SortSelect />
			</div>
		</div>

		<!-- Big screen -->
		<div class="hidden w-full flex-row items-center justify-between sm:flex">
			<div class="flex w-full flex-row justify-between">
				<FilterBox />
			</div>
		</div>
	</div>

	<div class="flex h-full w-full flex-col gap-4">
		<div class="flex h-full flex-col items-center justify-between">
			<!-- Checking if there are tasks to display -->
			{#if data.tasks.length > 0}
				<TaskList tasks={data.tasks} />
			{:else}
				<!-- No tasks found -->
				<div class="text-base-content mt-8 text-center text-lg opacity-60">
					Inga uppgifter hittades.
				</div>
			{/if}
		</div>
	</div>
</div>
