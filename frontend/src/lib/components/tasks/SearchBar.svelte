<script lang="ts">
	import { goto } from '$app/navigation';
	import { getParam, setQuery } from '$lib/params';
	import { MagnifyingGlass } from 'phosphor-svelte';

	let search = $derived(getParam('search', ''));
</script>

<!-- Search bar component -->
<search>
	<label class="input w-full sm:h-8 sm:w-50">
		<MagnifyingGlass size="16" />
		<input
			oninput={() => {
				goto(setQuery({ search, page: null }), {
					replaceState: true,
					keepFocus: true
				});
			}}
			type="search"
			class="grow text-sm"
			placeholder="Sök"
			bind:value={search}
		/>
	</label>
</search>
