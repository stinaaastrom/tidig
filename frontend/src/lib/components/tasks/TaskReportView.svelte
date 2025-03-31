<script lang="ts">
	import type { TaskWithUsers } from '$lib/db/schema';

	// import type { Task } from '$lib/types';
	import MemberGroup from './MemberGroup.svelte';

	interface Props {
		task: TaskWithUsers;
		selected?: boolean;
	}

	let { task, selected = false }: Props = $props();

	let users = Array(11).fill(
		'https://img.daisyui.com/images/stock/photo-1534528741775-53994a69daeb.webp'
	);
</script>

<div
	class="bg-base-200 card card-border flex w-full max-w-full flex-col gap-2 rounded-xl p-4 ring-offset-2 transition
             {selected ? 'ring-primary ring-2' : 'hover:ring-1'}"
>
	<div class="mb-4 flex items-center justify-between">
		<h2 class="text-lg font-bold">{task.name}</h2>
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
