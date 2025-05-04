<script lang="ts">
	import { goto } from '$app/navigation';
	import { setParam } from '$lib/state.svelte';

	function sortLink(sort: string) {
		goto(setParam('sort', sort), {
			replaceState: true,
			keepFocus: true
		});
	}

	function handleChange(event: Event) {
		const target = event.target as HTMLSelectElement;
		const value = target.value;
		sortLink(value);
	}
</script>

<fieldset class="fieldset w-full">
	<legend class="fieldset-legend">Sortera</legend>
	<select class="select w-full" onchange={handleChange}>
		<option disabled selected>Välj sortering</option>
		<option value="FavouriteAsc">Favorit</option>
		<option value="NameAsc">Namn (Stigande)</option>
		<option value="NameDesc">Namn (Avtagande)</option>
		<option value="ActivityAsc">Aktivitet (Stigande)</option>
		<option value="ActivityDesc">Aktivitet (Avtagande)</option>
		<option value="StatusAsc">Status (Stigande)</option>
		<option value="StatusDesc">Status (Avtagande)</option>
		<option value="StartDateAsc">Startdatum (Stigande)</option>
		<option value="StartDateDesc">Startdatum (Avtagande)</option>
		<option value="UsersAsc">Medlemmar (Stigande)</option>
		<option value="UsersDesc">Medlemmar (Avtagande)</option>
	</select>
</fieldset>
