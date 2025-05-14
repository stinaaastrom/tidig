<script lang="ts">
	import { Info, ArrowLeft } from 'phosphor-svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import TaskList from '$lib/components/tasks/TaskList.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import FilterBox from '$lib/components/tasks/FilterBox.svelte';
	import SortSelect from '$lib/components/tasks/SortSelect.svelte';
	import FilterSelect from '$lib/components/tasks/FilterSelect.svelte';
	import { page } from '$app/state';
	import { superForm } from 'sveltekit-superforms';
	import { toast } from 'svelte-sonner';

	const DEFAULT_RATE = 100;
	const NEXT_RATE = 5;
	const PERCENTAGES = Array.from({ length: 20 }, (_, i) => DEFAULT_RATE - i * NEXT_RATE);

	let { data } = $props();

	const { form, enhance, submit } = superForm(data.form, {
		dataType: 'json',
		resetForm: false,
		onChange: () => submit(),
		onResult: async ({ result }) => {
			if (result.type === 'error' || result.type === 'failure') {
				toast.error('Något gick fel när sysselsättningsgraden skulle uppdateras');
			} else {
				toast.success('Sysselsättningsgrad har uppdaterats');
			}
		}
	});
</script>

<svelte:head>
	<title>Profil - {$form.name}</title>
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
	<div class="flex w-full flex-col items-center gap-4 sm:flex-row sm:items-start sm:gap-10 sm:p-8">
		<div class="flex h-full items-center justify-center">
			<UserIcon user={$form} class="size-24 text-4xl" />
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
			<div class="flex flex-col gap-4 text-xl">
				<div>Namn: <span class="font-light">{$form.name}</span></div>
				<div>LiuId: <span class="font-light">{$form.liuId}</span></div>
				{#if page.url.pathname === '/user'}
					<div class="flex items-center gap-2">
						Sysselsättningsgrad:
						<form method="POST" use:enhance>
							<select class="select select-primary w-24" bind:value={$form.employmentPercentage}>
								{#each PERCENTAGES as percent (percent)}
									<option selected={percent === $form.employmentPercentage} value={percent}
										>{percent}%</option
									>
								{/each}
							</select>
						</form>
					</div>
				{/if}
			</div>
		</div>
	</div>

	<!-- Table description -->
	<div class="flex w-full flex-col gap-4">
		<h1 class="text-2xl font-bold">{$form.name}s uppgifter:</h1>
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
