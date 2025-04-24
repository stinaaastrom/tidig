<script lang="ts">
	import { Plus } from 'phosphor-svelte';
	import SearchBar from '$lib/components/tasks/SearchBar.svelte';
	import SortMenu from '$lib/components/tasks/SortMenu.svelte';
</script>

<div class="flex flex-col justify-between gap-4 sm:hidden">
	<div class="flex w-full flex-row justify-between">
		<SearchBar />
		<SortMenu />
	</div>
	<a href="/tasks/new" class="btn btn-primary btn-md flex items-center gap-2">
		<p>Skapa ny uppgift</p>
		<Plus size="24" />
	</a>
</div>

<div class="hidden flex-row items-center justify-between sm:flex">
	<SearchBar />
	<SortMenu />
	<a href="/tasks/new" class="btn btn-primary btn-md flex items-center gap-2">
		<p>Skapa ny uppgift</p>
		<Plus size="24" />
	</a>
</div>
