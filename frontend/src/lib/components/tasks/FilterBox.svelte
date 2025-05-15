<script lang="ts">
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import { getParam, setParam, getBooleanParam } from '$lib/params/client';
	import SearchBar from './SearchBar.svelte';
	import { schemas } from '$lib/api';
	import type { z } from 'zod';

	type FilterType = z.infer<typeof schemas.TaskFilteredBy>;

	const uid = $props.id();

	let selected = $derived(getParam('filter', 'Active')) as FilterType;
	let ownTasks = $derived(getBooleanParam('mytasks', false));
	let isProfile = $derived(page.url.pathname.startsWith('/profile'));

	const filters: { value: FilterType; label: string }[] = [
		{ value: 'Active', label: 'Aktiva' },
		{ value: 'Archived', label: 'Arkiverade' },
		{ value: 'All', label: 'Alla' }
	];

	function toggleFilter() {
		goto(setParam('filter', selected), {
			replaceState: true,
			keepFocus: true
		});
	}

	function showOwnTasks() {
		goto(setParam('mytasks', !ownTasks), {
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
		{#if page.data.session.role === 'Admin' && isProfile === false}
			<label class="label">
				<input
					type="checkbox"
					checked={ownTasks}
					class="toggle toggle-primary"
					onchange={showOwnTasks}
				/>
				Visa endast egna uppgifter
			</label>
		{/if}
	</div>

	<div class="hidden sm:flex">
		<SearchBar />
	</div>
</fieldset>
