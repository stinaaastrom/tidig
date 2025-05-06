<script lang="ts">
	import { goto } from '$app/navigation';
	import { setParam } from '$lib/state.svelte';
	import { schemas } from '$lib/api';
	import { z } from 'zod';
	import { page } from '$app/state';

	type SortType = z.infer<typeof schemas.TaskSortedBy>;

	let selected = $derived(page.url.searchParams.get('sort') || 'StartDateAsc') as SortType;

	const sortType = [
		{ value: 'Name', label: 'Namn' },
		{ value: 'Activity', label: 'Aktivitet' },
		{ value: 'Status', label: 'Status' },
		{ value: 'StartDate', label: 'Startdatum' },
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
	<select class="select w-full" onchange={sortLink} bind:value={selected}>
		<option value="" disabled>Välj sortering</option>
		<option value="FavouriteAsc">Favorit</option>
		{#each sortType as type (type)}
			<option value="{type.value}Asc">{type.label} (Stigande)</option>
			<option value="{type.value}Desc">{type.label} (Avtagande)</option>
		{/each}
	</select>
</fieldset>
