<script lang="ts">
	import type { FilterType } from '$lib/api';
	import FilterBox from './FilterBox.svelte';
	import SortBox from './SortSelect.svelte';

	type Props = {
		filteredBy: FilterType;
	};

	let { filteredBy }: Props = $props();
</script>

<!-- Sortera efter -->
<div class="dropdown sm:hidden">
	<div tabindex="0" role="button" class="btn h-10 w-full text-2xl whitespace-nowrap">Filter</div>

	<ul class="dropdown-content menu bg-base-100 rounded-box z-1 w-full p-2 text-left shadow-sm">
		<FilterBox {filteredBy} />
		<SortBox />
	</ul>
</div>
