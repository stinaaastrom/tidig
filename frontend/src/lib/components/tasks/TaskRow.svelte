<script lang="ts">
	import type { TaskView } from '$lib/api';
	import MemberGroup from '../users/MemberGroup.svelte';
	import { goto } from '$app/navigation';

	interface Props {
		task: TaskView;
		routePrefix: string;
	}

	let liuId = $state('');
	let { task, routePrefix }: Props = $props();
	let isFavorite = $state(false); //TODO: get information from database

	function favoriseTask() {
		// TODO: send information to database?
		isFavorite = !isFavorite;
	}

	$effect(() => {
		const url = new URL(location.href);
		liuId = url.searchParams.get('user') || '';
	});
</script>

<tr
	class="hover:bg-base-200 h-16 cursor-pointer"
	onclick={() =>
		goto(`${routePrefix}/${task.id ? task.id : 'helt fel'}${liuId ? `?user=${liuId}` : ''}`)}
>
	<td onclick={(event) => event.stopPropagation()}>
		<div class="rating items-center">
			<input
				type="checkbox"
				name={'rating-' + task.id}
				class="mask mask-star-2 checked:bg-primary"
				checked={isFavorite}
				aria-label="1 star"
				onclick={favoriseTask}
			/>
		</div>
	</td>
	<td
		class="max-w-[200px] overflow-hidden text-ellipsis whitespace-nowrap text-start font-bold"
		title={task.name}>{task.name}</td
	>

	<td class="max-w-[200px] overflow-hidden text-ellipsis whitespace-nowrap" title={task.activity}
		>{task.activity}</td
	>
	<td>{task.status}</td>
	<td>
		<a href="{routePrefix}/{task.id}?tab=members" class="justify-left flex w-full">
			<MemberGroup users={task.users} />
		</a>
	</td>
	<td>{task.startDate.split('T')[0]}</td>
</tr>
