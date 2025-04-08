<script lang="ts">
	import type { TaskWithUsers } from '$lib/db/schema';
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

<div class="bg-base-200 card card-border flex w-full max-w-2xl flex-col gap-2 p-4">
	<div class="mb-4 flex items-center justify-between">
		<div class="flex gap-2 text-center">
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
			<h2 class="text-lg font-bold">{task.name}</h2>
		</div>
		<a href="/tasks/{task.id}" class="btn btn-primary">Redigera</a>
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Aktivitet</p>
		{task.activity}
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Medlemmar: {task.members.length}</p>
		<!-- showprofile photos -->
		<MemberGroup users={task.members.map((member) => member.user)} />
	</div>
	<div>
		<div class="flex items-center justify-between">
			<p class="text-md">Start</p>
			<p class="text-md">Status</p>
		</div>
		<div class="flex items-center justify-between">
			<p class="font-bold">{task.created.toISOString().split('T')[0]}</p>
			<p class="font-bold">{task.status}</p>
		</div>
	</div>
</div>
