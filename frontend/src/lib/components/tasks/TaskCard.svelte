<script lang="ts">
	import type { TaskView } from '$lib/api';
	import MemberGroup from '../users/MemberGroup.svelte';
	import FavoriteStar from './FavoriteStar.svelte';

	interface Props {
		task: TaskView;
	}

	let { task }: Props = $props();
</script>

<a
	class="bg-base-200 card card-border flex w-full max-w-2xl overflow-hidden"
	href="/tasks/{task.id}?tab=members"
>
	<!-- Color card separately with a "header" and "content" part -->
	<div class="bg-primary-content/10 flex items-center justify-between p-4 gap-2">
		
		<h2
			class="max-w-1/2 overflow-hidden text-lg font-bold text-ellipsis whitespace-nowrap"
			title={task.name}
		>
			{task.name}
		</h2>
		<button type="button" class="p-1" onclick={(event) => event.stopPropagation()}>
			<FavoriteStar {task} />
		</button>
	</div>
	<div class="p-4 gap-2">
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
</a>
