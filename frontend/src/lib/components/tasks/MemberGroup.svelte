<script lang="ts">
	let { avatars }: { avatars: string[] } = $props();
</script>

<div class="avatar-group -space-x-4">
	{#each avatars.slice(0, 3) as avatar, i (i)}
		<div class="avatar">
			<div class="w-8">
				<img src={avatar} alt="Avatar" />
			</div>
		</div>
	{/each}
	{#if avatars.length > 3}
		<div class="avatar avatar-placeholder">
			<div class="bg-neutral text-neutral-content flex w-8 items-center justify-center">
				<span>+{avatars.length - 3}</span>
			</div>
		</div>
	{/if}
</div>
