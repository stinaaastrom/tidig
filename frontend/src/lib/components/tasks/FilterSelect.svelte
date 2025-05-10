<script lang="ts">
	import { goto } from '$app/navigation';
	import { getParam, setParam } from '$lib/params/client';

	type FilterType = 'All' | 'Active' | 'Archived';
	let { userRole, isProfile } = $props();

	let selected = $derived(getParam('filter') || 'All') as FilterType;
	let ownTasks = $derived(stringToBoolean(getParam('mytasks'))) as boolean;

	const filters: { value: FilterType; label: string }[] = [
		{ value: 'All', label: 'Alla' },
		{ value: 'Active', label: 'Aktiva' },
		{ value: 'Archived', label: 'Arkiverade' }
	];
	function stringToBoolean(str: string | null): boolean {
		if (str === null) {
			return false;
		}
		return str.toLowerCase() === 'true';
	}
	function toggleFilter() {
		goto(setParam('filter', selected), {
			replaceState: true,
			keepFocus: true
		});
	}
	function showOwnTasks() {
		ownTasks = !ownTasks;
		goto(setParam('mytasks', ownTasks), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Filtrera</legend>
	{#if userRole === 'Admin' && isProfile === false}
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
	<select class="select h-8 w-full" bind:value={selected} onchange={toggleFilter}>
		<option disabled selected>Välj sortering</option>
		{#each filters as filter (filter)}
			<option value={filter.value}>{filter.label}</option>
		{/each}
	</select>
</fieldset>
