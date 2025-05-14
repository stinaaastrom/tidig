<script lang="ts">
	import { onNavigate } from '$app/navigation';
	import type { TaskMonthView } from '$lib/api';

	type Props = {
		onRemove?: (task: TaskMonthView) => void;
	};
	let { onRemove = () => {} }: Props = $props();

	let dialog = $state() as HTMLDialogElement;
	let toRemove: TaskMonthView | undefined = $state();

	export const queryRemove = (task: TaskMonthView) => {
		// check if all tasks are 00:00 or ''
		const filledTimes = task.times.filter((t) => t.minutes !== '00:00' && t.minutes !== '');
		if (filledTimes.length === 0) {
			onRemove(task);
			return;
		}

		toRemove = task;
		dialog.showModal();
	};

	onNavigate(() => {
		if (toRemove) {
			toRemove = undefined;
		}
	});
</script>

<svelte:window
	onkeydown={(e) => {
		if (e.key === 'Escape' && dialog.open) {
			dialog.close();
		}
	}}
/>

<dialog
	bind:this={dialog}
	onclick={(e) => {
		if (e.target === dialog) {
			dialog.close();
		}
	}}
	class="modal"
>
	<div class="modal-box flex flex-col gap-2">
		<h3 class="text-lg font-bold">Ta bort uppgift - {toRemove?.name}</h3>
		<p>
			Den här uppgiften har rapporterad tid denna månad. Om du tar bort uppgiften försvinner all
			rapporterad tid.
		</p>
		<p class="underline">Är du säker på att du vill ta bort uppgiften?</p>

		<div class="modal-action mt-2 flex justify-between">
			<button
				onclick={() => {
					if (!toRemove?.id) return;
					dialog.close();
					onRemove(toRemove);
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
