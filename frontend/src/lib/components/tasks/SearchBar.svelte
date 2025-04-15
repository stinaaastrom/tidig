<script lang="ts">
	import { goto } from '$app/navigation';
	import { MagnifyingGlass } from 'phosphor-svelte';

	interface Props {
		searchQuery: string;
	}

	let { searchQuery }: Props = $props();

	// Update the search query when the form is submitted
	// keep the pageSize and sort params in the URL
	function updateSearch(event: Event) {
		event.preventDefault(); // Prevent the default form submission

		const url = new URL(window.location.href);
		url.searchParams.set('searchQuery', searchQuery);

		const sort = url.searchParams.get('sort');
		const pageSize = url.searchParams.get('pageSize');

		if (sort) url.searchParams.set('sort', sort);
		if (pageSize) url.searchParams.set('pageSize', pageSize);

		url.searchParams.set('currentPage', '1');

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
		<label class="input max-w-50">
			<MagnifyingGlass size="16" />
			<input
				oninput={updateSearch}
				type="search"
				class="grow"
				placeholder="Sök"
				bind:value={searchQuery}
			/>
		</label>
	</form>
</search>
