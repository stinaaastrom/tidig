<script lang="ts">
	import { enhance } from '$app/forms';
	import type { TaskView } from '$lib/api';
	import { Star } from 'phosphor-svelte';
	import { toast } from 'svelte-sonner';

	interface Props {
		task: TaskView;
	}
	let { task }: Props = $props();

	let isFavourite = $derived(task.isFavourite);

	let action = $derived(`/tasks/${task.id}?/${isFavourite ? 'unfavorite' : 'favorite'}`);
	let weight: 'fill' | 'regular' = $derived(isFavourite ? 'fill' : 'regular');
	let activeClass = $derived(isFavourite ? 'fill-primary' : '');
</script>

<form
	method="POST"
	{action}
	use:enhance={() => {
		// On submit, eagerly update the UI
		isFavourite = !isFavourite;

		return async ({ result }) => {
			// If error or failure, revert the change
			// and show an error message
			const text = isFavourite
				? 'Uppgiften kunde inte markerats som favorit'
				: 'Uppgiften kunte inte tas bort från favoriter';
			if (result.type === 'failure' || result.type === 'error') {
				isFavourite = !isFavourite;
				toast.error(text);
				return;
			}
		};
	}}
>
	<button type="submit" class="cursor-pointer">
		<Star size="20" {weight} class={activeClass} />
	</button>
</form>
