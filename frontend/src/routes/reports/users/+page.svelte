<script lang="ts">
	import Table from '$lib/components/report/Table.svelte';

	let { data } = $props();
</script>

<div class="p-4">
	<h2 class="text-xl">Arbetad tid för alla användare</h2>
	<Table rows={data.rows} />
</div>
