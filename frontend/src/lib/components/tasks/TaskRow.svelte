<script lang="ts">
	import type { TaskView } from '$lib/api';
	import MemberGroup from '../users/MemberGroup.svelte';
	import FavoriteStar from './FavoriteStar.svelte';

	interface Props {
		task: TaskView;
	}

	let { task }: Props = $props();

</script>

<tr class="hover:bg-base-200 h-16">
	<td><FavoriteStar task={task}></FavoriteStar>
	</td>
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
