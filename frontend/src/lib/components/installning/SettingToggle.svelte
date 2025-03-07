<script>
	export let title = '';
	let enabled = false;
</script>

<div class="bg-base-200 flex items-center justify-between rounded-lg p-4 shadow">
	<span class="text-lg font-medium">{title}</span>
	<button
		class="focus:ring-info relative h-6 w-12 rounded-full transition-all focus:ring-2 focus:outline-none"
		class:bg-base-300={!enabled}
		class:bg-primary={enabled}
		on:click={() => (enabled = !enabled)}
		aria-label={enabled ? 'Disable ' + title : 'Enable ' + title}
	>
		<span
			class="absolute top-1 left-1 h-4 w-4 transform rounded-full bg-white shadow transition-transform"
			class:translate-x-6={enabled}
		></span>
	</button>
</div>
