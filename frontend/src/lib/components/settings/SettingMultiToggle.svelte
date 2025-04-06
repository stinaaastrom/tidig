<script lang="ts">
	let { title, options, selected = null } = $props();
	if (selected === null) {
		selected = options[0];
	}
</script>

<div class="bg-base-200 flex flex-col items-center rounded-lg p-4 shadow">
	<span class="mb-2 text-center text-lg font-medium">{title}</span>
	<div class="join flex w-full justify-center">
		{#each options as option (option)}
			<input
				class="join-item btn checked:bg-primary"
				style="width: calc(100% / {options.length})"
				type="radio"
				name={title}
				aria-label={option}
				bind:group={selected}
				value={option}
			/>
		{/each}
	</div>
</div>
