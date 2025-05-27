<script lang="ts">
	import { goto } from '$app/navigation';
	import { schemas } from '$lib/api';
	import { getParam, setParam } from '$lib/params';
	import { z } from 'zod';

	type SortValue = z.infer<typeof schemas.TaskSortedBy>;

	type SortType = {
		asc: SortValue;
		desc: SortValue;
		label: string;
	};

	let selected = $derived(getParam('sort') || 'StartDateAsc') as SortValue;

	const sortTypes: SortType[] = [
		{ asc: 'FavouriteAsc', desc: 'FavouriteDesc', label: 'Favorit' },
		{ asc: 'NameAsc', desc: 'NameDesc', label: 'Namn' },
		{ asc: 'ActivityAsc', desc: 'ActivityDesc', label: 'Aktivitet' },
		{ asc: 'UsersAsc', desc: 'UsersDesc', label: 'Användare' },
		{ asc: 'StartDateAsc', desc: 'StartDateDesc', label: 'Startdatum' },
		{ asc: 'EndDateAsc', desc: 'EndDateDesc', label: 'Slutdatum' },
		{ asc: 'StatusAsc', desc: 'StatusDesc', label: 'Status' }
	];

	function updateSort() {
		goto(setParam('sort', selected), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Sortera</legend>
	<select class="select select-primary w-full" onchange={updateSort} bind:value={selected}>
		<option value="" disabled>Välj sortering</option>
		{#each sortTypes as sortType (sortType.asc)}
			<option value={sortType.asc}>{sortType.label} (Stigande)</option>
			<option value={sortType.desc}>{sortType.label} (Avtagande)</option>
		{/each}
	</select>
</fieldset>
