<script lang="ts">
	import type { TaskView } from '$lib/api';
	import MemberGroup from '../users/MemberGroup.svelte';
	import { goto } from '$app/navigation';
	import FavoriteStar from './FavoriteStar.svelte';
	import { setQuery } from '$lib/params/client';

	interface Props {
		task: TaskView;
		liuId: string;
	}

	let { task, liuId }: Props = $props();
</script>

<tr
	class="hover:bg-base-200 h-[65px] cursor-pointer"
	onclick={() => goto(setQuery({ user: liuId }, `/tasks/${task.id}`))}
>
	<td onclick={(event) => event.stopPropagation()}>
		<FavoriteStar {task} />
	</td>
	<td
		class="max-w-[200px] overflow-hidden text-start font-bold text-ellipsis whitespace-nowrap"
		title={task.name}>{task.name}</td
	>

	<td class="max-w-[200px] overflow-hidden text-ellipsis whitespace-nowrap" title={task.activity}
		>{task.activity}</td
	>
	<td>{task.status}</td>
	<td>
		<a href="tasks/{task.id}?tab=members" class="justify-left flex w-full">
			<MemberGroup users={task.users} />
		</a>
	</td>
	<td>{task.startDate.split('T')[0]}</td>
</tr>
