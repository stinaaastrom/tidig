<script lang="ts">
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import { DEFAULT } from '$lib';
	import { schemas } from '$lib/api';
	import { getBooleanParam, getNumberParam, getParam, setQuery } from '$lib/params';
	import SearchBar from './SearchBar.svelte';
	import type { z } from 'zod';

	type FilterType = z.infer<typeof schemas.TaskFilteredBy>;

	const uid = $props.id();

	// eslint-disable-next-line no-magic-numbers
	const OPTIONS = [10, 25, 50, 100];
	const ALL = 10000; // Represents "All" in the page size options

	let isProfile = $derived(page.url.pathname.startsWith('/user'));

	let ownTasks = $derived(getBooleanParam('mytasks', false));
	let selected = $derived(getParam('filter', DEFAULT.filteredBy)) as FilterType;
	let pageSize = $derived(getNumberParam('pageSize', DEFAULT.pageSize));

	const filters: { value: FilterType; label: string }[] = [
		{ value: 'Active', label: 'Aktiva' },
		{ value: 'Archived', label: 'Arkiverade' },
		{ value: 'All', label: 'Alla' }
	];
</script>

<fieldset
	class="fieldset bg-base-100 border-base-300 rounded-box m-auto flex w-full flex-row items-center justify-between border px-4 pb-4"
>
	<legend class="fieldset-legend">Filtrera uppgifter</legend>
	<div class="flex flex-row items-center gap-6">
		{#each filters as filter (filter)}
			<label class="label cursor-pointer gap-2">
				<input
					type="radio"
					name="filter-{uid}"
					class="radio"
					value={filter.value}
					bind:group={selected}
					onchange={() =>
						goto(setQuery({ filter: selected, page: null }), {
							replaceState: true,
							keepFocus: true
						})}
				/>
				<span>{filter.label}</span>
			</label>
		{/each}
		{#if page.data.session.role === 'Admin' && isProfile === false}
			<label class="label">
				<input
					type="checkbox"
					checked={ownTasks}
					class="toggle toggle-primary"
					onchange={() =>
						goto(setQuery({ mytasks: !ownTasks, page: null }), {
							replaceState: true,
							keepFocus: true
						})}
				/>
				Visa enbart mina uppgifter
			</label>
		{/if}
	</div>

	<div class="hidden sm:flex items-center gap-2">
		Antal:
		<select
			class="select w-24 mr-2"
			bind:value={pageSize}
			onchange={() =>
				goto(setQuery({ pageSize, page: null }), { replaceState: true, keepFocus: true })}
		>
			<option disabled selected>Välj antal</option>
			{#each OPTIONS as option (option)}
				<option value={option}>{option}</option>
			{/each}
			<option value={ALL}>Alla</option>
		</select>
		<SearchBar />
	</div>
</fieldset>
