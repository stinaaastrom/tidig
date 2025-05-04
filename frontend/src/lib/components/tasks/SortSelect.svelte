<script lang="ts">
	import { goto } from '$app/navigation';
	import { setParam } from '$lib/state.svelte';

	type SortType =
		| 'NameAsc'
		| 'NameDesc'
		| 'ActivityAsc'
		| 'ActivityDesc'
		| 'StartDateAsc'
		| 'StartDateDesc'
		| 'StatusAsc'
		| 'StatusDesc'
		| 'FavouriteAsc'
		| 'UsersAsc'
		| 'UsersDesc';

	type Props = {
		sortedBy: SortType;
	};

	let { sortedBy }: Props = $props();

	const sortType = [
		{ value: 'Name', label: 'Namn' },
		{ value: 'Activity', label: 'Aktivitet' },
		{ value: 'Status', label: 'Status' },
		{ value: 'StartDate', label: 'Startdatum' },
		{ value: 'Users', label: 'Medlemmar' }
	];

	function sortLink() {
		goto(setParam('sort', sortedBy), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Sortera</legend>
	<select class="select w-full" onchange={sortLink} bind:value={sortedBy}>
		<option value="" disabled>Välj sortering</option>
		<option value="FavouriteAsc">Favorit</option>
		{#each sortType as type (type)}
			<option value="{type.value}Asc">{type.label} (Stigande)</option>
			<option value="{type.value}Desc">{type.label} (Avtagande)</option>
		{/each}
	</select>
</fieldset>
