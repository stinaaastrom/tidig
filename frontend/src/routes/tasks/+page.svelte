<script lang="ts">
	import { Plus } from 'phosphor-svelte';
	import Task from '$lib/components/tasks/Task.svelte';
	import type { PageProps } from './$types';
	import MemberGroup from '$lib/components/tasks/MemberGroup.svelte';

	let { data }: PageProps = $props();
</script>

<h1 class="text-2xl font-bold">Uppgifter</h1>
<div class="bg-base-200 rounded-box flex items-center justify-between p-4 font-medium">
	<span> Skapa ny </span>
	<a href="/tasks/new" class="btn btn-primary btn-lg btn-square">
		<Plus size="24" />
	</a>
</div>
<div class="flex flex-col gap-4 sm:hidden">
	{#each data.tasks as task (task.id)}
		<Task {task} />
	{/each}
</div>

<div class="hidden overflow-x-auto sm:block">
	<table class="table text-left">
		<!-- head -->
		<thead>
			<tr>
				<th>
					<a href="/tasks?sort=name"> Namn </a>
				</th>
				<th>
					<a href="/tasks?sort=activity"> Aktivitet </a>
				</th>
				<th>
					<a href="/tasks?sort=status"> Status </a>
				</th>
				<th>
					<a href="/tasks?sort=start"> Start </a>
				</th>
				<th>
					<a href="/tasks?sort=members"> Medlemmar </a>
				</th>
				<th></th>
			</tr>
		</thead>
		<tbody>
			<!-- row 1 -->
			{#each data.tasks as task (task.id)}
				<tr class="hover:bg-base-200 min-h-16">
					<td class="text-start font-bold">{task.name}</td>
					<td>{task.activity}</td>
					<td>{task.status}</td>
					<td>{task.created.toISOString().split('T')[0]}</td>
					<td>
						<a href="/tasks/{task.id}?tab=members" class="flex w-full justify-left ">
							<MemberGroup users={task.members.map((member) => member.user)} />
						</a>
					</td>
					<td>
						<div class="flex justify-end ">
							<a href={`/tasks/${task.id}`} class="btn btn-primary btn-sm"> Redigera </a>
						</div>
					</td>
				</tr>
			{/each}
		</tbody>
	</table>
</div>
