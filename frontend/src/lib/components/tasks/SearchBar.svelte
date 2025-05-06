<script lang="ts">
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import { setQuery } from '$lib/state.svelte';
	import { MagnifyingGlass } from 'phosphor-svelte';

	// Update the search query when the form is submitted
	// keep the pageSize and sort params in the URL

	let query = $derived(page.url.searchParams.get('search') || '');

	function updateSearch() {
		goto(setQuery({ search: `${query}`, page: `1` }), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<!-- Search bar component -->
<search>
	<label class="input w-full sm:h-8 sm:w-50">
		<MagnifyingGlass size="16" />
		<input
			oninput={updateSearch}
			type="search"
			class="grow text-sm"
			placeholder="Sök"
			bind:value={query}
		/>
	</label>
</search>
