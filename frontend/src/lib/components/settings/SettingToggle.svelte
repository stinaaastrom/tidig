<script>
	let { title, checked = false } = $props();
</script>

<div class="bg-base-200 flex items-center justify-between rounded-lg p-4 shadow">
	<span class="text-lg font-medium">{title}</span>
	<input type="checkbox" bind:checked class="toggle checked:bg-primary" />
</div>
