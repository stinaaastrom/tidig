<script lang="ts">
	import { goto } from '$app/navigation';
	import { getParam, setParam } from '$lib/params/client';
	import SearchBar from './SearchBar.svelte';

	type FilterType = 'All' | 'Active' | 'Archived';

	const uid = $props.id();

	let selected = $derived(getParam('filter') || 'All') as FilterType;

	const filters: { value: FilterType; label: string }[] = [
		{ value: 'All', label: 'Alla' },
		{ value: 'Active', label: 'Aktiva' },
		{ value: 'Archived', label: 'Arkiverade' }
	];

	function toggleFilter() {
		goto(setParam('filter', selected), {
			replaceState: true,
			keepFocus: true
		});
	}
</script>

<fieldset
	class="fieldset bg-base-100 border-base-300 rounded-box m-auto flex w-full flex-row items-center justify-between border px-4 pb-4"
>
	<legend class="fieldset-legend">Filtrera uppgifter</legend>
	<div class="flex flex-row items-center gap-6">
		{#each filters as filter (filter)}
			<label class="label cursor-pointer gap-2">
				<input
					type="radio"
					name="filter-{uid}"
					class="radio"
					value={filter.value}
					bind:group={selected}
					onchange={toggleFilter}
				/>
				<span>{filter.label}</span>
			</label>
		{/each}
	</div>
	<div class="hidden sm:flex">
		<SearchBar />
	</div>
</fieldset>
