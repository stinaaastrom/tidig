<script lang="ts">
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import { getParam, setParam, getBooleanParam } from '$lib/params/client';
	import { schemas } from '$lib/api';
	import type { z } from 'zod';

	type FilterType = z.infer<typeof schemas.TaskFilteredBy>;

	let selected = $derived(getParam('filter', 'Active')) as FilterType;
	let ownTasks = $derived(getBooleanParam('mytasks'));
	let isProfile = $derived(page.url.pathname.startsWith('/profile'));

	const filters: { value: FilterType; label: string }[] = [
		{ value: 'Active', label: 'Aktiva' },
		{ value: 'Archived', label: 'Arkiverade' },
		{ value: 'All', label: 'Alla' }
	];

	function toggleFilter() {
		goto(setParam('filter', selected), {
			replaceState: true,
			keepFocus: true
		});
	}
	function showOwnTasks() {
		goto(setParam('mytasks', ownTasks), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Filtrera</legend>
	<select class="select select-primary h-8 w-full" bind:value={selected} onchange={toggleFilter}>
		<option disabled selected>Välj sortering</option>
		{#each filters as filter (filter)}
			<option value={filter.value}>{filter.label}</option>
		{/each}
	</select>
	{#if page.data.session.role === 'Admin' && isProfile === false}
		<label class="label">
			<input
				type="checkbox"
				checked={ownTasks}
				class="toggle toggle-primary"
				onclick={showOwnTasks}
			/>
			Visa endast egna uppgifter
		</label>
	{/if}
</fieldset>
