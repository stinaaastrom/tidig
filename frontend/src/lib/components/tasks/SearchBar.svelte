<script lang="ts">
	import { goto } from '$app/navigation';
	import { MagnifyingGlass } from 'phosphor-svelte';

	let searchQuery = $state('');

	// Update the search query when the form is submitted
	// keep the pageSize and sort params in the URL
	function updateSearch(event: Event) {
		event.preventDefault(); // Prevent the default form submission

		const url = new URL(window.location.href);
		url.searchParams.set('search', searchQuery);

		url.searchParams.set('page', '1');

		// Keep the focus on the search bar
		goto(url.toString(), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<!-- Search bar component -->
<search>
	<form>
		<label class="input w-full sm:h-8 sm:w-50">
			<MagnifyingGlass size="16" />
			<input
				oninput={updateSearch}
				type="search"
				class="grow text-sm"
				placeholder="Sök"
				bind:value={searchQuery}
			/>
		</label>
	</form>
</search>
