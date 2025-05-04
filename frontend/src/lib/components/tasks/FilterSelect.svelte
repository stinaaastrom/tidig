<script lang="ts">
	import { goto } from '$app/navigation';
	import type { FilterType } from '$lib/api';
	import { setParam } from '$lib/state.svelte';

	type Props = {
		filteredBy: FilterType;
	};

	let { filteredBy }: Props = $props();

	function handleFilterChange(event: Event) {
		const target = event.target as HTMLSelectElement;
		const filter = target.value as FilterType;
		toggleFilter(filter);
	}

	function toggleFilter(filter: FilterType) {
		goto(setParam('filter', filter), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Filtrera</legend>
	<select class="select h-8 w-full" bind:value={filteredBy} onchange={handleFilterChange}>
		<option disabled selected>Välj sortering</option>
		<option value="All">Alla</option>
		<option value="Active">Aktiva</option>
		<option value="Archived">Arkiverade</option>
	</select>
</fieldset>
