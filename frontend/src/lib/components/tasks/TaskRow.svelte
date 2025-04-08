<script lang="ts">
	import type { TaskWithUsers } from '$lib/db/schema';
	// import type { Task } from '$lib/types';
	import MemberGroup from './MemberGroup.svelte';

	interface Props {
		task: TaskWithUsers;
	}

	let { task }: Props = $props();
	let isFavorite = $state(false); //TODO: get information from database

	function favoriseTask() {
		// TODO: send information to database?
		isFavorite = !isFavorite;
	}
</script>

<tr class="hover:bg-base-200 h-18">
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
	<td class="text-start font-bold">{task.name}</td>
	<td>{task.activity}</td>
	<td>{task.status}</td>
	<td>{task.created.toISOString().split('T')[0]}</td>
	<td>
		<a href="/tasks/{task.id}?tab=members" class="justify-left flex w-full">
			<MemberGroup users={task.members.map((member) => member.user)} />
		</a>
	</td>
	<td>
		<div class="flex justify-end">
			<a href="tasks/{task.id}" class="btn btn-primary btn-sm"> Redigera </a>
		</div>
	</td>
</tr>
