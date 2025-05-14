<script lang="ts">
	import { goto } from '$app/navigation';
	import { getParam, setParam } from '$lib/params/client';
	import { schemas } from '$lib/api';
	import { z } from 'zod';

	type SortType = z.infer<typeof schemas.TaskSortedBy>;

	let selected = $derived(getParam('sort') || 'StartDateAsc') as SortType;

	const sortType = [
		{ value: 'Favourite', label: 'Favorit' },
		{ value: 'Name', label: 'Namn' },
		{ value: 'Activity', label: 'Aktivitet' },
		{ value: 'Status', label: 'Status' },
		{ value: 'StartDate', label: 'Startdatum' },
		{ value: 'EndDate', label: 'Slutdatum' },
		{ value: 'Users', label: 'Medlemmar' }
	];

	function sortLink() {
		goto(setParam('sort', selected), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Sortera</legend>
	<select class="select select-primary w-full" onchange={sortLink} bind:value={selected}>
		<option value="" disabled>Välj sortering</option>
		{#each sortType as type (type)}
			<option value="{type.value}Asc">{type.label} (Stigande)</option>
			<option value="{type.value}Desc">{type.label} (Avtagande)</option>
		{/each}
	</select>
</fieldset>
