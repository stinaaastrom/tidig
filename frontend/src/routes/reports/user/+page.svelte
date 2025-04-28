<script lang="ts">
	import { goto } from '$app/navigation';
	import Table from '$lib/components/report/Table.svelte';
	import UserSearch from '$lib/components/tasks/UserSearch.svelte';
	import { setParam } from '$lib/state.svelte.js';

	let { data } = $props();
</script>

<div class="p-4">
	<h2 class="text-xl">Arbetad tid för användare</h2>
	<UserSearch
		onselect={(user) => {
			goto(setParam('user', user.id));
		}}
	/>
	{#if data.rows}
		<Table rows={data.rows} />
	{/if}
</div>
