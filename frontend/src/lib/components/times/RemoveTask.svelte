<script module lang="ts">
	let current: TaskView | TaskMonthView | undefined = $state();

	export const setRemoveTask = (task: TaskView | TaskMonthView) => {
		current = task;
	};
</script>

<script lang="ts">
	import { invalidateAll, onNavigate } from '$app/navigation';
	// import { page } from '$app/state';
	import type { TaskMonthView, TaskView } from '$lib/api';
	import type { CalendarDate } from '@internationalized/date';

	type Props = {
		currentDate: CalendarDate;
	};
	let { currentDate }: Props = $props();

	let removeTaskDialog = $state() as HTMLDialogElement;

	const removeTask = async (taskId: string) => {
		// POST to /api/task/{taskId}/removeMonth
		await fetch(`/api/task/${taskId}/removeMonth`, {
			method: 'POST',
			body: JSON.stringify({ year: currentDate.year, month: currentDate.month }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		await invalidateAll();
	};

	onNavigate(() => {
		if (current) {
			current = undefined;
		}
	});
</script>

<svelte:window
	onkeydown={(e) => {
		if (e.key === 'Escape' && removeTaskDialog.open) {
			removeTaskDialog.close();
		}
	}}
/>

<dialog
	bind:this={removeTaskDialog}
	open={current !== undefined}
	onclick={(e) => {
		if (e.target === removeTaskDialog) {
			removeTaskDialog.close();
		}
	}}
	class="modal"
>
	<div class="modal-box flex flex-col gap-2">
		<h3 class="text-lg font-bold">Ta bort uppgift - {current?.name}</h3>
		<p>
			Den här uppgiften har rapporterad tid denna månad. Om du tar bort uppgiften försvinner all
			rapporterad tid.
		</p>
		<p class="underline">Är du säker på att du vill ta bort uppgiften?</p>

		<div class="modal-action mt-2 flex justify-between">
			<button
				onclick={async () => {
					if (!current?.id) return;
					await removeTask(current?.id);
					removeTaskDialog.close();
				}}
				class="btn btn-error"
			>
				Ta bort uppgift</button
			>
			<form method="dialog">
				<button class="btn">Stäng</button>
			</form>
		</div>
	</div>
</dialog>
