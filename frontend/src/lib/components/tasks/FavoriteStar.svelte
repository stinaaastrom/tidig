<script lang="ts">
	import { enhance } from '$app/forms';
	import type { TaskView } from '$lib/api';
	import { Star } from 'phosphor-svelte';

	interface Props {
		task: TaskView;
	}
	let { task }: Props = $props();

	let action = $derived(`/tasks/${task.id}?/${task.isFavourite ? 'unfavorite' : 'favorite'}`);
	let weight: 'fill' | 'regular' = $derived(task.isFavourite ? 'fill' : 'regular');
	let activeClass = $derived(task.isFavourite ? 'fill-primary' : '');
</script>

<form method="POST" {action} use:enhance>
	<button type="submit" class="cursor-pointer">
		<Star size="20" {weight} class={activeClass} />
	</button>
</form>
