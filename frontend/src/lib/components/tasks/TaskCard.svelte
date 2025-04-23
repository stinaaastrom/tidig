<script lang="ts">
	import type { TaskView } from '$lib/api';
	import MemberGroup from '../users/MemberGroup.svelte';
	import FavoriteStar from './FavoriteStar.svelte';
	
	interface Props {
		task: TaskView;
	}

	let { task }: Props = $props();

</script>

<div class="bg-base-200 card card-border flex w-full max-w-2xl flex-col gap-2 p-4">
	<div class="mb-4 flex items-center justify-between">
		<FavoriteStar task={task}></FavoriteStar>
		<h2
			class="max-w-1/2 overflow-hidden text-lg font-bold text-ellipsis whitespace-nowrap"
			title={task.name}
		>
			{task.name}
		</h2>
		<a href="/tasks/{task.id}" class="btn btn-primary">Redigera</a>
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
</div>
