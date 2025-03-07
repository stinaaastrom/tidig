<script lang="ts">
	export let title: string = '';
	export let options: string[] = [];
	let selectedIndex: number = 0;

	function selectOption(index: number): void {
		selectedIndex = index;
	}
</script>

<div class="bg-base-200 flex flex-col rounded-lg p-4 shadow">
	<span class="mb-2 text-lg font-medium">{title}</span>
	<div class="flex overflow-hidden rounded-lg border">
		{#each options as option, index}
			<button
				class="flex-1 py-2 text-center transition-colors"
				class:bg-primary={selectedIndex === index}
				class:bg-base-300={selectedIndex !== index}
				on:click={() => selectOption(index)}
			>
				{option}
			</button>
		{/each}
	</div>
</div>
