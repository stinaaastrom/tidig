<script lang="ts">
	import type { TaskView } from '$lib/api';

	type Props = {
		tasks: TaskView[];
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
			{#each tasks as task (task)}
				<tr>
					<td>
						<a href={`/tasks/${task.id}`} class="link">
							{task.name}
						</a>
					</td>
				</tr>
			{/each}
			{#if tasks.length === 0}
				<tr>
					<td>Inga uppgifter tilldelade</td>
				</tr>
			{/if}
		</tbody>
	</table>
</div>
