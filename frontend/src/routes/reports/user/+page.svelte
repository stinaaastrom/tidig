<script lang="ts">
	import { goto } from '$app/navigation';
	import Table from '$lib/components/report/Table.svelte';
	import UserSearch from '$lib/components/tasks/UserSearch.svelte';
	import { setParam } from '$lib/state.svelte.js';

	let { data } = $props();
</script>

<div class="flex flex-col gap-2 p-4">
	<h2 class="text-xl">Arbetad tid för {data.user?.liuId ?? 'användare'}</h2>
	<UserSearch
		onselect={(user) => {
			goto(setParam('user', user.id), { replaceState: true });
		}}
	/>
	{#if data.rows}
		<Table rows={data.rows} />
	{/if}
</div>
