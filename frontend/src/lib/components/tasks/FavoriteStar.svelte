<script lang="ts">
	import type { TaskView } from "$lib/api";

	interface Props {
		task: TaskView;
	}
	let { task }: Props = $props();

    let isFavorite = $state(task.isFavourite);
	

	function favoriseTask() {
		// Function is called when star is clicked and 
        // determines if the star has been checked or unchecked 
		isFavorite = !isFavorite;
		if (isFavorite) { // checked
			favoriteTask();
		} else { // unchecked
			unfavoriteTask();
		}
	}

	async function favoriteTask() {
        const response = await fetch(`/api/favorite?taskId=${task.id}`, {
			method: 'POST'
		});
		console.log("response:", response.status);
    }	

	async function unfavoriteTask() {
		const response = await fetch(`/api/favorite?taskId=${task.id}`, {
			method: 'DELETE'
		});
		console.log("response:", response.status);
	}
</script>


<div class="rating items-center">
    <input
        type="checkbox"
        name={'rating-' + task}
        class="mask mask-star-2 checked:bg-primary"
        checked={isFavorite}
        aria-label="1 star"
        onclick={favoriseTask}
    />
</div>