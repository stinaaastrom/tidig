<script lang="ts">
	import { taskStatusSwedish, type TaskWithUsers } from '$lib/db/schema';

	// import type { Task } from '$lib/types';
	import MemberGroup from './MemberGroup.svelte';

	import { type Task } from './types';

	interface Props {
		task: Task;
	}

	let { task }: Props = $props();
</script>

<div class="bg-base-200 card card-border flex max-w-lg flex-col gap-2 p-4">
	<div class="mb-4 flex items-center justify-between">
		<h2 class="text-lg font-bold">{task.name}</h2>
		<a href="/tasks/{task.id}" class="btn btn-primary">Redigera</a>
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Aktivitet</p>
		{task.activity}
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Medlemmar: {task.members.length}</p>
		<!-- showprofile photos -->
		<!-- <MemberGroup users={task.members.map((member) => member.user)} /> -->
	</div>
	<div>
		<div class="flex items-center justify-between">
			<p class="text-md">Start</p>
			<p class="text-md">Status</p>
		</div>
		<div class="flex items-center justify-between">
			<p class="font-bold">{new Date(task.startDate).toISOString().split('T')[0]}</p>
			<p class="font-bold">{task.status}</p>
			<p class="font-bold">{taskStatusSwedish(task.status)}</p>
		</div>
	</div>
</div>
