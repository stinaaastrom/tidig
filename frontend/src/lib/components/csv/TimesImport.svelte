<script lang="ts">
	import { pushState } from '$app/navigation';
	import { page } from '$app/state';
	import { MINUTES } from '$lib';
	import type { TaskMonthView } from '$lib/api';
	import { UploadSimple } from 'phosphor-svelte';
	import { z } from 'zod';

	type TaskRow = {
		taskId: string;
		times: {
			date: string;
			minutes: string;
		}[];
	};

	type RowError = {
		row: number;
		message: string;
	};

	type Props = {
		tasks: TaskMonthView[];
		onsubmit?: (rows: TaskRow[]) => void;
	};
	let { tasks, onsubmit = () => {} }: Props = $props();

	let dialog = $state() as HTMLDialogElement;
	let dropzone = $state() as HTMLDivElement;
	let overDropzone = $state(false);
	let fileInput = $state() as HTMLInputElement;

	let errors = $state<RowError[]>([]);

	// Matches: HH:MM
	const timeColonSchema = z.string().regex(/^\d{1,2}:\d{2}$/);
	// Matches: H:MM
	const timeHourOnlySchema = z.string().regex(/^\d{1,2}$/);
	// Matches: H.M
	const timeDecimalSchema = z.string().regex(/^\d{1,2}\.\d$/);

	const PAD_TIME = 2;
	export const formatTime = (time: string): string => {
		if (time === '0' || time === '') return '00:00';

		if (timeColonSchema.safeParse(time).success) {
			const [hours, minutes] = time.split(':');
			return `${hours.padStart(PAD_TIME, '0')}:${minutes}`;
		}

		if (timeHourOnlySchema.safeParse(time).success) {
			return `${time.padStart(PAD_TIME, '0')}:00`;
		}

		if (timeDecimalSchema.safeParse(time).success) {
			const [hours, fraction] = time.split('.');
			const minutes = Math.round(parseFloat(`0.${fraction}`) * MINUTES)
				.toString()
				.padStart(PAD_TIME, '0');
			return `${hours.padStart(PAD_TIME, '0')}:${minutes}`;
		}

		throw new Error(`Ogiltig tidsformat: ${time}`);
	};

	// Matches: YYYY-MM-DD
	const isoDateSchema = z.string().regex(/^\d{4}-\d{2}-\d{2}$/);

	const parse = (csv: string): TaskRow[] => {
		const lines = csv.split('\n');
		const header = lines[0].split(',');
		const rows: TaskRow[] = [];

		errors = [];

		const MIN_HEADERS = 3;
		// Check the header format, it should be:
		// Uppgift,2023-01-01,2023-01-02,...,Id
		if (header.length < MIN_HEADERS) {
			// errors.push('Ogiltig CSV-fil. Förväntar mig minst 3 kolumner. "Uppgift", datum och "Id".');
			errors.push({
				row: 0,
				message: 'Ogiltig CSV-fil. Förväntar mig minst 3 kolumner. "Uppgift", datum och "Id".'
			});
			return [];
		}

		// Check if the first column is "Uppgift" and the last column is "Id"
		if (header[0] !== 'Uppgift' || header[header.length - 1] !== 'Id') {
			errors.push({
				row: 0,
				message: 'Ogiltig CSV-fil. Förväntar "Uppgift" och "Id" i första och sista kolumnen.'
			});
			return [];
		}

		// Check if the date columns are in the correct format
		for (let i = 1; i < header.length - 1; i++) {
			if (!isoDateSchema.safeParse(header[i]).success) {
				errors.push({
					row: 0,
					message: `Ogiltig datumformat: ${header[i]}. Förväntar YYYY-MM-DD.`
				});
				return [];
			}
		}

		for (let i = 1; i < lines.length; i++) {
			const row = lines[i].split(',');
			if (row.length !== header.length) continue;
			const task: TaskRow = { times: [], taskId: row[row.length - 1] };

			if (!tasks.some((existingTask) => existingTask.id === task.taskId)) {
				errors.push({
					row: i + 1,
					message: `Uppgift hittades inte. Testa att ladda ner mallfilen igen.`
				});
				continue;
			}

			try {
				for (let j = 1; j < row.length - 1; j++) {
					task.times.push({ date: header[j], minutes: formatTime(row[j]) });
				}
				rows.push(task);
			} catch (error) {
				errors.push({
					row: i + 1,
					message: `Rad ${i + 1}: ${error}.`
				});
			}
		}
		return rows;
	};

	const handleFile = async (file: File) => {
		const reader = new FileReader();
		reader.onload = async (e) => {
			const csvData = e.target?.result;

			const rows = parse(csvData as string);
			if (errors.length > 0) {
				return;
			}
			onsubmit(rows);
			dialog.close();
		};
		// if it isnt a csv file, show an error
		if (!file.name.endsWith('.csv')) {
			errors.push({
				row: 0,
				message: 'Ogiltig filtyp. Förväntar en CSV-fil.'
			});
			return;
		}
		reader.readAsText(file);
	};

	const handleFileSelect = async (event: Event) => {
		const file = (event.target as HTMLInputElement).files?.[0];
		if (!file) return;
		await handleFile(file);
	};

	const openDialog = () => {
		if (!page.state.csvDialogOpen) {
			errors = [];
			pushState('', { csvDialogOpen: true });
		}
	};
</script>

<svelte:window
	ondragover={openDialog}
	onkeydown={(e) => {
		if (e.key === 'Escape' && page.state.csvDialogOpen) {
			dialog.close();
		}
	}}
/>

<button type="button" class="btn btn-primary btn-outline btn-sm sm:btn-md" onclick={openDialog}
	>CSV Import</button
>

<dialog
	bind:this={dialog}
	onclick={(e) => {
		if (e.target === dialog && page.state.csvDialogOpen) {
			dialog.close();
		}
	}}
	onclose={() => {
		history.back();
	}}
	class="modal"
	open={page.state.csvDialogOpen}
>
	<div class="modal-box">
		<h3 class="text-lg font-bold">Importera data från CSV</h3>
		<!-- <p class="py-4">Press ESC key or click the button below to close</p> -->
		<div
			tabindex="0"
			role="button"
			ondrop={(e) => {
				e.preventDefault();
				overDropzone = false;
				const file = e.dataTransfer?.files[0];
				if (file) {
					handleFile(file);
				}
			}}
			ondragover={(e) => {
				e.preventDefault();
				overDropzone = true;
			}}
			onclick={() => fileInput.click()}
			onkeydown={(e) => {
				if (e.key === 'Enter' || e.key === ' ') {
					e.preventDefault();
					fileInput.click();
				}
			}}
			ondragleave={(e) => {
				e.preventDefault();
				// Check if we're still within the dropzone bounds
				const rect = e.currentTarget.getBoundingClientRect();
				const { clientX, clientY } = e;

				if (
					clientX < rect.left ||
					clientX >= rect.right ||
					clientY < rect.top ||
					clientY >= rect.bottom
				) {
					overDropzone = false;
				}
			}}
			aria-label="Drop your CSV file here"
			bind:this={dropzone}
			class="rounded-box border-base-content/20 hover:bg-base-200 mt-2 flex h-40 w-full cursor-pointer flex-col items-center justify-center gap-2 border-2 border-dashed transition duration-100 ease-in-out"
			class:bg-base-200={overDropzone}
		>
			{#if overDropzone}
				<p class="text-primary">Släpp filen här</p>
			{:else}
				<UploadSimple size="32" />
				<p class="text-center">
					<span class="font-bold">Klicka här</span> eller dra och släpp fil
				</p>
			{/if}
		</div>
		{#if errors.length > 0}
			<div class="mt-4 flex w-full flex-col">
				<p class="text-error mb-1">Fel vid importering:</p>
				<div class="rounded-box border-base-content/5 bg-base-100 overflow-x-auto border">
					<table class="table">
						<thead>
							<tr>
								<th class="w-2 text-center">Rad</th>
								<th>Fel</th>
							</tr>
						</thead>
						<tbody>
							{#each errors as error (error.row)}
								<tr>
									<td class="w-2 text-center font-bold">{error.row}</td>
									<td>{error.message}</td>
								</tr>
							{/each}
						</tbody>
					</table>
				</div>
				<p class="fieldset-label mt-1 text-sm">
					Vänligen kontrollera filens format och försök igen.
				</p>
			</div>
		{/if}
		<div class="modal-action">
			<button class="btn btn-error" type="button" onclick={() => dialog.close()}>Stäng</button>
		</div>
	</div>
</dialog>

<input type="file" bind:this={fileInput} style="display: none;" onchange={handleFileSelect} />
