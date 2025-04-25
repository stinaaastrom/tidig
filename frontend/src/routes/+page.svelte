<script lang="ts">
	import { parseDate } from '@internationalized/date';
	import { ArrowLeft, ArrowRight, UploadSimple } from 'phosphor-svelte';
	import { superForm } from 'sveltekit-superforms';
	import { type CalendarDate } from '@internationalized/date';
	import SearchBox from '$lib/components/timeReport/AddTaskSearchBar.svelte';
	// import type { Task } from '$lib/db/schema';
	import { invalidateAll } from '$app/navigation';
	import { getRandomQuote } from '$lib/data/quotes';
	import type { TimeView, TaskView } from '$lib/api';
	import * as csv from '$lib/csv.svelte';

	const USE_QUOTES = true;

	let { data } = $props();

	let importButton = $state() as HTMLDialogElement;
	let dropzone = $state() as HTMLDivElement;
	let overDropzone = $state(false);
	let fileInput = $state() as HTMLInputElement;

	const { form, enhance, errors } = superForm(data.form, {
		dataType: 'json'
	});

	let currentDate = $state(parseDate(data.dateStart));

	$effect(() => {
		currentDate = parseDate(data.dateStart);
	});

	const handleFile = async (file: File) => {
		console.log('File uploaded');
		const reader = new FileReader();
		reader.onload = async (e) => {
			const csvData = e.target?.result;
			const rows = csv.parse(csvData as string);

			console.log($form.tasks);
			rows.forEach((row) => {
				const taskName = row.task;
				const taskIndex = $form.tasks.findIndex((task) => task.name === taskName);
				console.log('Task index:', taskIndex);
				row.times.forEach((time) => {
					if (time.minutes === '00:00') return;
					const timeIndex = $form.tasks[taskIndex].times.findIndex(
						(t) => t.date.split('T')[0] === time.date
					);
					console.log('Time date:', time.date);
					console.log('Time index:', timeIndex);
					if (timeIndex !== -1) {
						$form.tasks[taskIndex].times[timeIndex].minutes = time.minutes;
					}
				});
			});
		};
		reader.readAsText(file);
	};

	const handleFileSelect = async (event: Event) => {
		const file = (event.target as HTMLInputElement).files?.[0];
		if (!file) return;
		await handleFile(file);
	};

	// Swedish short form of weekdays, Mån, Tis, Ons, Tor, Fre, Lör, Sön
	const getDayText = (date: string) => {
		const d = new Date(date);
		const formatter = new Intl.DateTimeFormat('sv-SE', { weekday: 'short' });
		const parts = formatter.formatToParts(d);
		const day = parts.find((part) => part.type === 'weekday')?.value;
		return day?.slice(0, 3).toUpperCase();
	};

	const getDayNumber = (date: string) => {
		return date.split('T')[0].split('-')[2];
	};

	// A function to format the time in HH:MM format
	// It takes a string of one of the following formats:
	// 1. 08:00 -> 08:00
	// 2. 8:00 -> 08:00
	// 3. 8 -> 08:00
	// 4. 4.5 -> 04:30
	// 5. 4 -> 04:00
	// 6. 0.5 -> 00:30
	// 7. 0 -> 00:00
	// If the string is not in one of these formats, it returns an empty string
	const formatTime = (time: string): string => {
		if (/^\d{1,2}:\d{2}$/.test(time)) {
			// Matches HH:MM or H:MM
			const [hours, minutes] = time.split(':');
			return `${hours.padStart(2, '0')}:${minutes}`;
		} else if (/^\d{1,2}$/.test(time)) {
			// Matches H or HH
			return `${time.padStart(2, '0')}:00`;
		} else if (/^\d{1,2}\.\d$/.test(time)) {
			// Matches H.M (decimal format)
			const [hours, fraction] = time.split('.');
			const minutes = Math.round(parseFloat(`0.${fraction}`) * 60)
				.toString()
				.padStart(2, '0');
			return `${hours.padStart(2, '0')}:${minutes}`;
		} else if (time === '0') {
			return '00:00';
		}
		return '';
	};

	const formatFormTime = (taskIndex: number, timeIndex: number) => {
		const time = $form.tasks[taskIndex].times[timeIndex].minutes;
		const formattedTime = formatTime(time);
		if (formattedTime) {
			$form.tasks[taskIndex].times[timeIndex].minutes = formattedTime;
		}
	};

	const getWeekend = (date: string) => {
		const SUNDAY = 0;
		const SATURDAY = 6;
		return [SUNDAY, SATURDAY].includes(new Date(date).getDay()); // Lördag eller söndag
	};

	const getMonth = (date: CalendarDate): string => {
		switch (date.month) {
			case 1:
				return 'Januari';
			case 2:
				return 'Februari';
			case 3:
				return 'Mars';
			case 4:
				return 'April';
			case 5:
				return 'Maj';
			case 6:
				return 'Juni';
			case 7:
				return 'Juli';
			case 8:
				return 'Augusti';
			case 9:
				return 'September';
			case 10:
				return 'Oktober';
			case 11:
				return 'November';
			case 12:
				return 'December';
			default:
				throw new Error('Invalid month');
		}
	};

	const addTaskToMonth = async (task: TaskView) => {
		// POST to /api/task/{taskId}/addMonth
		await fetch(`/api/task/${task.id}/addMonth`, {
			method: 'POST',
			body: JSON.stringify({ year: currentDate.year, month: currentDate.month }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		await invalidateAll();
	};

	const getTimeId = (time: TimeView) => {
		return `${time.taskId}-${time.userId}-${time.date}`;
	};
</script>

<svelte:head>
	<title>Tidsredovisning</title>
</svelte:head>

<!-- Header -->
<div class="flex items-center justify-between">
	<div class="flex items-center gap-4">
		<h1 class="text-2xl font-bold">Tidsredovisning</h1>
		<h1 class="text-2xl font-light">-</h1>
		<h1 class="text-2xl font-light">{getMonth(currentDate)} {currentDate.year}</h1>
	</div>
	<div class="join">
		<div class="tooltip" data-tip="Föregående månad">
			<a href="/?date={currentDate.subtract({ months: 1 })}" class="btn join-item"><ArrowLeft /></a>
		</div>
		<div class="tooltip" data-tip="Nästa månad">
			<a href="/?date={currentDate.add({ months: 1 })}" class="btn join-item"><ArrowRight /></a>
		</div>
	</div>
</div>

<!-- Form -->
<form method="POST" use:enhance action="?/registerTimes">
	<div class="rounded-box border-base-content/5 bg-base-100 max-h-[75vh] overflow-x-auto border">
		<table class="table-pin-rows table-pin-cols table">
			<!-- Form header -->
			<thead>
				<tr>
					<th class="z-10 py-2">
						<!-- <div class="sm:w-40"></div> -->
						<div class="flex w-40">
							<!-- <button class="btn btn-primary">
								<Plus />
								Uppgift</button
							> -->
							<SearchBox onselect={addTaskToMonth} />
						</div>
					</th>
					{#each $form.tasks[0]?.times as time (getTimeId(time))}
						<td class="px-0 py-2">
							<div
								class="flex w-12 flex-col items-center text-center font-normal"
								class:text-error={getWeekend(time.date)}
							>
								<div>{getDayText(time.date)}</div>
								<div class="text-base-content">{getDayNumber(time.date)}</div>
							</div>
						</td>
					{/each}
				</tr>
			</thead>

			<!-- Form body -->
			<tbody>
				{#each $form.tasks as task, taskIndex (task.id)}
					<tr class="hover:bg-base-200">
						<th class="z-10 py-2" title={task.name}>
							{task.name.slice(0, 25)}{task.name.length > 25 ? '...' : ''}
						</th>
						{#each task.times as time, timeIndex (getTimeId(time))}
							<td class="p-0">
								<div class="relative">
									<input
										type="text"
										name="time"
										class="peer w-full rounded-none text-center"
										autocomplete="off"
										autocapitalize="none"
										autocorrect="off"
										bind:value={$form.tasks[taskIndex].times[timeIndex].minutes}
										onblur={() => formatFormTime(taskIndex, timeIndex)}
										onkeydown={(e) => {
											if (e.key === 'Enter') {
												formatFormTime(taskIndex, timeIndex);
											}
										}}
									/>

									<div
										class="bg-base-100 rounded-box absolute top-6 left-1/2 z-10 hidden w-16 -translate-x-1/2 p-2 text-center shadow-md peer-focus:block"
									>
										{formatTime($form.tasks[taskIndex].times[timeIndex].minutes) || 'Okänt'}
									</div>

									{#if $errors.tasks?.[taskIndex]?.times?.[timeIndex]?.minutes}
										<div class="text-error absolute top-4 left-1/2 -translate-x-1/2">Error</div>
									{/if}
								</div>
							</td>
						{/each}
					</tr>
				{:else}
					<tr>
						<td class="text-center">
							<div class="h-32 flex items-center justify-center flex-col gap-2">
								{#if USE_QUOTES}
									<blockquote class="flex flex-col items-end gap-2">
										{#key currentDate}
											<p>"{getRandomQuote()}"</p>
										{/key}
										<footer class="text-sm italic">- Sun Tzu, The Art of War</footer>
									</blockquote>
								{:else}
									<p class="text-lg">Inga uppgifter tillagda</p>
								{/if}
							</div>
						</td>
					</tr>
				{/each}
			</tbody>
		</table>
	</div>

	<div class="flex justify-between">
		{#if $form.tasks.length > 0}
			<button type="submit" class="btn btn-primary mt-4">Spara ändringar</button>
			<div class="mt-4 flex gap-2">
				<button
					onclick={() => console.log(csv.download($form.tasks, currentDate))}
					type="button"
					class="btn btn-primary btn-outline">Exportera CSV</button
				>
				<button
					type="button"
					class="btn btn-primary btn-outline"
					onclick={() => importButton.showModal()}>Importera CSV</button
				>
			</div>
		{:else}
			<button formaction="?/copyMonths" type="submit" class="btn btn-success mt-4"
				>Kopiera uppgifter från tidigare månad</button
			>
		{/if}
	</div>
</form>

<dialog bind:this={importButton} class="modal">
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
		<div class="modal-action">
			<button class="btn btn-error" type="button" onclick={() => importButton.close()}>Stäng</button
			>
		</div>
	</div>
</dialog>

<input type="file" bind:this={fileInput} style="display: none;" onchange={handleFileSelect} />

<style>
	th:not(:last-child),
	td:not(:last-child) {
		border-right: var(--border) solid color-mix(in oklch, var(--color-base-content) 5%, #0000);
	}
</style>
