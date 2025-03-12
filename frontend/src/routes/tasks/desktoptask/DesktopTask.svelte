<script lang="ts">
	import { Butterfly, Plus } from 'phosphor-svelte';
	import Uppgift from '$lib/components/tasks/Task.svelte';
	import MemberGroup from '$lib/components/tasks/MemberGroup.svelte';
	let users = Array(11).fill(
		'https://img.daisyui.com/images/stock/photo-1534528741775-53994a69daeb.webp'
	);

	let { tasks } = $props();
</script>

<div class="flex flex-col gap-4">
	<h1 class="text-2xl font-bold">Uppgifter</h1>
	<div class="bg-base-200 rounded-box flex items-center justify-between p-4 font-medium">
		<button class="btn btn-primary"> Skapa ny </button>
	</div>
	<div class="overflow-x-auto">
		<table class="table-zebra table">
			<!-- head -->
			<thead>
				<tr>
					<th>Namn</th>
					<th>Aktivitet-ID</th>
					<th>Medlemmar</th>
					<th>Start</th>
					<th>Status</th>
				</tr>
			</thead>
			<tbody>
				{#each tasks as task (task.name)}
					<tr>
						<th>{task.name}</th>
						<td>{task.activity}</td>
						<td class="flex items-center gap-4"
							>{task.members.length} <MemberGroup avatars={users} /></td
						>
						<td>{task.created.toISOString().split('T')[0]}</td>
						<td class="capitalize">{task.status}</td>
						<td><button class="btn btn-primary btn-xs"> Redigera </button></td>
					</tr>
				{/each}
			</tbody>
		</table>
	</div>
</div>
