<script lang="ts">
	import { goto } from '$app/navigation';

	interface Props {
		searchQuery: string;
	}

	let { searchQuery }: Props = $props();

	// Update the search query when the form is submitted
	// keep the limit and sort params in the URL
	function updateSearch(event: Event) {
		event.preventDefault(); // Prevent the default form submission

		const url = new URL(window.location.href);
		url.searchParams.set('searchQuery', searchQuery);

		const sort = url.searchParams.get('sort');
		const limit = url.searchParams.get('limit');

		if (sort) url.searchParams.set('sort', sort);
		if (limit) url.searchParams.set('limit', limit);

		url.searchParams.set('skip', '0');

		// Keep the focus on the search bar
		goto(url.toString(), {
			keepFocus: true
		});
	}
</script>

<!-- Search bar component -->
<search>
	<form>
		<label class="input max-w-50">
			<svg class="h-[1em] opacity-50" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"
				><g
					stroke-linejoin="round"
					stroke-linecap="round"
					stroke-width="2.5"
					fill="none"
					stroke="currentColor"
					><circle cx="11" cy="11" r="8"></circle><path d="m21 21-4.3-4.3"></path></g
				></svg
			>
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
