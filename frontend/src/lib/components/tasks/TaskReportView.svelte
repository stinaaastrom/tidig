<script lang="ts">
	import type { TaskWithUsers } from '$lib/db/schema';

	interface Props {
		task: TaskWithUsers;
		selected?: boolean;
	}

	let { task, selected = false }: Props = $props();
</script>

<div
	class="bg-base-200 card card-border flex w-full max-w-full flex-col gap-2 rounded-xl p-4 ring-offset-2 transition
             {selected ? 'ring-primary ring-2' : 'hover:ring-1'}"
>
	<div class="mb-2 flex items-center justify-between">
		<h2 class="text-lg font-bold">{task.name}</h2>
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Aktivitet:</p>
		{#if task.activity}
			{task.activity}
		{:else}
			<span class="text-error">Inget aktivitetsnummer</span>
		{/if}
	</div>
</div>
