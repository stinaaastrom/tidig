<script lang="ts">
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import { DEFAULT } from '$lib';
	import { schemas } from '$lib/api';
	import { getBooleanParam, getNumberParam, getParam, setQuery } from '$lib/params';
	import type { z } from 'zod';

	type FilterType = z.infer<typeof schemas.TaskFilteredBy>;

	// eslint-disable-next-line no-magic-numbers
	const OPTIONS = [10, 25, 50, 100];
	const ALL = 10000; // Represents "All" in the page size options

	let isProfile = $derived(page.url.pathname.startsWith('/user'));

	let selected = $derived(getParam('filter', DEFAULT.filteredBy)) as FilterType;
	let ownTasks = $derived(getBooleanParam('mytasks', false));
	let pageSize = $derived(getNumberParam('pageSize', DEFAULT.pageSize));

	const filters: { value: FilterType; label: string }[] = [
		{ value: 'Active', label: 'Aktiva' },
		{ value: 'Archived', label: 'Arkiverade' },
		{ value: 'All', label: 'Alla' }
	];
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Filtrera</legend>
	<select
		class="select select-primary h-8 w-full"
		bind:value={selected}
		onchange={() =>
			goto(setQuery({ filter: selected, page: null }), {
				replaceState: true,
				keepFocus: true
			})}
	>
		<option disabled selected>Välj sortering</option>
		{#each filters as filter (filter)}
			<option value={filter.value}>{filter.label}</option>
		{/each}
	</select>
	{#if isProfile === false}
		<label class="label">
			<input
				type="checkbox"
				class="toggle toggle-primary"
				bind:checked={ownTasks}
				onchange={() =>
					goto(setQuery({ mytasks: ownTasks, page: null }), {
						replaceState: true,
						keepFocus: true
					})}
			/>
			Visa endast egna uppgifter
		</label>
	{/if}
	<span class="font-bold">Antal</span>
	<select
		class="select w-full mr"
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
</fieldset>
