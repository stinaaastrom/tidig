<script lang="ts">
	import Table from '$lib/components/report/Table.svelte';

	let { data } = $props();
</script>

<div class="p-4">
	<h2 class="text-xl">Arbetad tid för alla uppgifter</h2>
	<Table rows={data.rows}>
		{#snippet title(item)}
			<a href="/tasks/{item.id}" class="link h-full w-full">
				{item.name}
			</a>
		{/snippet}
	</Table>
</div>
