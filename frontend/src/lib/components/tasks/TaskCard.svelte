<script lang="ts">
	import type { TaskView } from '$lib/api';
	import MemberGroup from '../users/MemberGroup.svelte';

	interface Props {
		task: TaskView;
		routePrefix: string;
	}

	let { task, routePrefix }: Props = $props();
	let isFavorite = $state(false); //TODO: get information from database

	function favoriseTask() {
		// TODO: send information to database?
		isFavorite = !isFavorite;
	}
</script>

<a
	class="bg-base-200 card card-border flex w-full max-w-2xl flex-col gap-2 p-4"
	href="/{routePrefix}/{task.id}?tab=members"
>
	<div class="mb-4 flex items-center justify-between">
		<div class="rating">
			<input
				type="checkbox"
				name={'rating-' + task}
				class="mask mask-star-2 checked:bg-primary"
				checked={isFavorite}
				aria-label="1 star"
				onclick={favoriseTask}
			/>
		</div>
		<h2
			class="max-w-1/2 overflow-hidden text-lg font-bold text-ellipsis whitespace-nowrap"
			title={task.name}
		>
			{task.name}
		</h2>
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Aktivitet</p>
		{task.activity}
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Medlemmar: {task.users.length}</p>
		<MemberGroup users={task.users} />
	</div>
	<div>
		<div class="flex items-center justify-between">
			<p class="text-md">Start</p>
			<p class="text-md">Status</p>
		</div>
		<div class="flex items-center justify-between">
			<p class="font-bold">{task.startDate.split('T')[0]}</p>
			<p class="font-bold">{task.status}</p>
		</div>
	</div>
</a>
