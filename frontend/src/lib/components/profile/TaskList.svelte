<script lang="ts">
	type Props = {
		tasks: {
			userId: string | null;
			taskId: string | null;
			task: {
				id: string;
				name: string;
				status: 'active' | 'archived';
				activity: string | null;
				created: Date;
			} | null;
		}[];
	};

	let { tasks }: Props = $props();
</script>

<div class="overflow-x-auto">
	<table class="table-compact table w-full">
		<thead>
			<tr>
				<th>Uppgift</th>
			</tr>
		</thead>
		<tbody>
			{#each tasks as task (task.task?.id)}
				<tr>
					<td>{task.task?.name}</td>
				</tr>
			{/each}
		</tbody>
	</table>
</div>
