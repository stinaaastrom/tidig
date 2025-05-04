<script lang="ts">
	import { goto } from '$app/navigation';
	import type { FilterType } from '$lib/api';
	import { setParam } from '$lib/state.svelte';
	import SearchBar from './SearchBar.svelte';

	type Props = {
		filteredBy: FilterType;
	};

	let { filteredBy }: Props = $props();

	const uid = $props.id();

	function toggleFilter(filter: FilterType) {
		goto(setParam('filter', filter), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset
	class="fieldset bg-base-100 border-base-300 rounded-box m-auto flex w-full flex-row items-center justify-between border px-4 pb-4"
>
	<legend class="fieldset-legend">Filtrera uppgifter</legend>
	<!-- Filter options -->
	<div class="flex flex-row items-center gap-6">
		<label class="label cursor-pointer gap-2">
			<input
				type="radio"
				name="filter-{uid}"
				value="All"
				class="radio"
				checked={filteredBy === 'All'}
				onchange={() => toggleFilter('All')}
			/>
			<span>All</span>
		</label>
		<label class="label cursor-pointer gap-2">
			<input
				type="radio"
				name="filter-{uid}"
				value="Active"
				class="radio"
				checked={filteredBy === 'Active'}
				onchange={() => toggleFilter('Active')}
			/>
			<span>Active</span>
		</label>
		<label class="label cursor-pointer gap-2">
			<input
				type="radio"
				name="filter-{uid}"
				value="Archived"
				class="radio"
				checked={filteredBy === 'Archived'}
				onchange={() => toggleFilter('Archived')}
			/>
			<span>Archived</span>
		</label>
	</div>
	<div class="hidden sm:flex">
		<SearchBar />
	</div>
</fieldset>
