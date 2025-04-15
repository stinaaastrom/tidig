<script lang="ts">
	import type { TaskView } from '$lib/api';
	import MemberGroup from './MemberGroup.svelte';

	interface Props {
		task: TaskView;
	}

	let { task }: Props = $props();
</script>

<tr class="hover:bg-base-200 h-18">
	<td class="text-start font-bold">{task.name}</td>
	<td>{task.activity}</td>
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
