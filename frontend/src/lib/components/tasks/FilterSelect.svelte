<script lang="ts">
	import { goto } from '$app/navigation';
	import { setParam } from '$lib/state.svelte';

	type FilterType = 'All' | 'Active' | 'Archived';

	type Props = {
		filteredBy: FilterType;
	};

	let { filteredBy }: Props = $props();

	const filters: { value: FilterType; label: string }[] = [
		{ value: 'All', label: 'Alla' },
		{ value: 'Active', label: 'Aktiva' },
		{ value: 'Archived', label: 'Arkiverade' }
	];

	function toggleFilter() {
		goto(setParam('filter', filteredBy), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Filtrera</legend>
	<select class="select h-8 w-full" bind:value={filteredBy} onchange={toggleFilter}>
		<option disabled selected>Välj sortering</option>
		{#each filters as filter (filter)}
			<option value={filter.value}>{filter.label}</option>
		{/each}
	</select>
</fieldset>
