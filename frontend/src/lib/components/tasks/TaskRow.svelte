<script lang="ts">
	import type { TaskView } from '$lib/api';
	import MemberGroup from '../users/MemberGroup.svelte';

	interface Props {
		task: TaskView;
	}

	let { task }: Props = $props();
	let isFavorite = $state(task.isFavourite);
	

	function favoriseTask() {
		// Function called when star is clicked and determines if the star has been checked or unchecked 
		isFavorite = !isFavorite;
		if (isFavorite) {
			favoriteTask();
		} else {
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

<tr class="hover:bg-base-200 h-16">
	<td
		><div class="rating items-center">
			<input
				type="checkbox"
				name={'rating-' + task}
				class="mask mask-star-2 checked:bg-primary"
				checked={isFavorite}
				aria-label="1 star"
				onclick={favoriseTask}
			/>
		</div></td
	>
	<td
		class="max-w-[200px] overflow-hidden text-start font-bold text-ellipsis whitespace-nowrap"
		title={task.name}>{task.name}</td
	>
	<td class="max-w-[200px] overflow-hidden text-ellipsis whitespace-nowrap" title={task.activity}
		>{task.activity}</td
	>
	<td>{task.status}</td>
	<td>{task.startDate.split('T')[0]}</td>
	<td>
		<a href="/tasks/{task.id}?tab=members" class="justify-left flex w-full">
			<MemberGroup users={task.users} />
		</a>
	</td>
	<td>
		<div class="flex justify-end">
			<a href="tasks/{task.id}" class="btn btn-primary btn-sm"> Redigera </a>
		</div>
	</td>
</tr>
