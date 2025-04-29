<script lang="ts">
	import type { TaskView } from '$lib/api';

	interface Props {
		task: TaskView;
	}
	let { task }: Props = $props();

	function toggleTaskFavorite() {
		// Function is called when star is clicked and
		// determines if the star has been checked or unchecked
		task.isFavourite = !task.isFavourite;
		if (task.isFavourite) {
			favoriteTask();
		} else {
			unfavoriteTask();
		}
	}

	async function favoriteTask() {
		await fetch(`/api/favorite?taskId=${task.id}`, {
			method: 'POST'
		});
	}

	async function unfavoriteTask() {
		await fetch(`/api/favorite?taskId=${task.id}`, {
			method: 'DELETE'
		});
	}
</script>

<div class="rating items-center">
	<input
		type="checkbox"
		name={`rating-${task}`}
		class="mask mask-star-2 checked:bg-primary"
		checked={task.isFavourite}
		aria-label="1 star"
		onchange={toggleTaskFavorite}
	/>
</div>
