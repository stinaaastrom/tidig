<script lang="ts">
	import { parseDate, CalendarDate, today, parseDateTime } from '@internationalized/date';
	import { ArrowLeft, ArrowRight, X } from 'phosphor-svelte';
	import { superForm } from 'sveltekit-superforms';
	import SearchBox from '$lib/components/timeReport/TaskSearch.svelte';
	import { invalidateAll, pushState } from '$app/navigation';
	import { getRandomQuote } from '$lib/data/quotes';
	import type { TimeView, TaskView, TaskMonthView } from '$lib/api';
	import CsvTimesImport from '$lib/components/csv/TimesImport.svelte';
	import TimesExport from '$lib/components/csv/TimesExport.svelte';
	import { page } from '$app/state';
	import { MINUTES, TIMEZONE } from '$lib';
	import DateAnimate from '$lib/components/timeReport/DateAnimate.svelte';
	import { getParam, setParam } from '$lib/state.svelte.js';

	const USE_QUOTES = true;
	const MAX_NAME_LENGTH = 25;
	const MIN_COLS = 2;

	let removeTaskDialog = $state() as HTMLDialogElement;
	let lastSave = $state(new Date());

	let { data } = $props();

	const { form, enhance, errors, delayed } = superForm(data.form, {
		dataType: 'json',
		delayMs: 200,
		onResult: async () => {
			lastSave = new Date();
		},
		taintedMessage: 'Du har osparade ändringar. Vill du verkligen lämna sidan?'
	});

	let currentDate = $derived(parseDate(getParam('date', today(TIMEZONE).toString())));

	// Swedish short form of weekdays, Mån, Tis, Ons, Tor, Fre, Lör, Sön
	const MONTH_LENGTH = 3;
	const getDayText = (date: string) => {
		const d = new Date(date);
		const formatter = new Intl.DateTimeFormat('sv-SE', { weekday: 'short' });
		const parts = formatter.formatToParts(d);
		const day = parts.find((part) => part.type === 'weekday')?.value;
		return day?.slice(0, MONTH_LENGTH).toUpperCase();
	};

	const getDayNumber = (date: string) => parseDateTime(date.split('+')[0]).day;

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

	const TIME_PADDING = 2;
	const formatTime = (time: string): string => {
		if (/^\d{1,2}:\d{2}$/.test(time)) {
			// Matches HH:MM or H:MM
			const [hours, minutes] = time.split(':');
			return `${hours.padStart(TIME_PADDING, '0')}:${minutes}`;
		} else if (/^\d{1,2}$/.test(time)) {
			// Matches H or HH
			return `${time.padStart(TIME_PADDING, '0')}:00`;
		} else if (/^\d{1,2}\.\d$/.test(time)) {
			// Matches H.M (decimal format)
			const [hours, fraction] = time.split('.');
			const minutes = Math.round(parseFloat(`0.${fraction}`) * MINUTES)
				.toString()
				.padStart(TIME_PADDING, '0');
			return `${hours.padStart(TIME_PADDING, '0')}:${minutes}`;
		} else if (time === '0') {
			return '00:00';
		}
		return '';
	};

	const timeToMinutes = (time: string): number => {
		if (time === '00:00') return 0;

		try {
			const [hours, minutes] = time.split(':');
			return parseInt(hours) * MINUTES + parseInt(minutes);
		} catch {
			return 0;
		}
	};

	const getTotalForDate = (date: string, tasks: TaskMonthView[]) => {
		const total = tasks.reduce((acc, task) => {
			const time = task.times.find((t) => t.date.startsWith(date));
			if (time && time.minutes !== '00:00' && time.minutes !== '') {
				return acc + timeToMinutes(time.minutes);
			}
			return acc;
		}, 0);

		// if total is 0 or not a number, return empty string
		if (total === 0 || isNaN(total)) return '';

		return `${Math.floor(total / MINUTES)
			.toString()
			.padStart(TIME_PADDING, '0')}:${(total % MINUTES).toString().padStart(TIME_PADDING, '0')}`;
	};

	const formatFormTime = (taskIndex: number, timeIndex: number) => {
		const time = $form.tasks[taskIndex].times[timeIndex].minutes;
		const formattedTime = formatTime(time);
		if (formattedTime) {
			$form.tasks[taskIndex].times[timeIndex].minutes = formattedTime;

			// submitButton.click();
		}
	};

	const getWeekend = (date: string) => {
		const SUNDAY = 0;
		const SATURDAY = 6;
		return [SUNDAY, SATURDAY].includes(new Date(date).getDay()); // Lördag eller söndag
	};

	const getMonth = (date: CalendarDate): string => {
		const months = [
			'Januari',
			'Februari',
			'Mars',
			'April',
			'Maj',
			'Juni',
			'Juli',
			'Augusti',
			'September',
			'Oktober',
			'November',
			'December'
		];
		return months[date.month - 1];
	};

	const addTask = async (task: TaskView) => {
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

	const getTimeId = (time: TimeView) => `${time.taskId}-${time.userId}-${time.date}`;
</script>

<svelte:head>
	<title>Tidsredovisning</title>
</svelte:head>

<svelte:window
	onkeydown={(e) => {
		if (e.key === 'Escape' && removeTaskDialog.open) {
			removeTaskDialog.close();
		}
	}}
/>

<!-- Header -->
<div class="flex items-center justify-between">
	<div class="flex items-center gap-4">
		<h1 class="text-2xl font-bold">
			Tidsredovisning

			<span class="hidden sm:inline">-</span>
			<br class="sm:hidden" />
			<span class="font-light">
				{getMonth(currentDate)}
				{currentDate.year}
			</span>
		</h1>
	</div>
	<div class="join">
		<div class="tooltip" data-tip="Föregående månad">
			<a
				href={setParam('date', String(currentDate.subtract({ months: 1 })))}
				class="btn join-item btn-sm sm:btn-md"><ArrowLeft /></a
			>
		</div>
		<div class="tooltip" data-tip="Nuvarande månad">
			<a href={setParam('date', String(today(TIMEZONE)))} class="btn join-item btn-sm sm:btn-md">
				Idag
			</a>
		</div>
		<div class="tooltip" data-tip="Nästa månad">
			<a
				href={setParam('date', String(currentDate.add({ months: 1 })))}
				class="btn join-item btn-sm sm:btn-md"><ArrowRight /></a
			>
		</div>
	</div>
</div>

<form method="POST" use:enhance action="?/registerTimes">
	<div
		class="rounded-box border-base-content/5 bg-base-100 max-h-[75vh] overflow-x-auto overflow-y-auto border"
	>
		<table class="table-pin-rows table-pin-cols table">
			<thead>
				<tr>
					<th class="z-10 h-13 py-2 sm:h-16">
						<div class="flex w-20 sm:w-40">
							<SearchBox onselect={addTask} selectedTasks={$form.tasks.map((task) => task)} />
						</div>
					</th>
					{#each $form.tasks[0]?.times as time (getTimeId(time))}
						<td class="px-0 py-2">
							<div
								class="flex w-full min-w-12 flex-col items-center text-center text-xs font-normal sm:text-sm"
								class:text-error={getWeekend(time.date)}
							>
								<div>{getDayText(time.date)}</div>
								<div class="text-base-content text-xs sm:text-sm">{getDayNumber(time.date)}</div>
							</div>
						</td>
					{/each}
					<td class="bg-base-100 right-0 left-0 w-16 sm:sticky"></td>
				</tr>
			</thead>

			<tbody>
				{#if $form.tasks.length > 0}
					{#each $form.tasks as task, taskIndex (task.id)}
						{@const dataExists = $form.tasks[taskIndex].times.some(
							(time) => time.minutes !== '00:00' && time.minutes !== ''
						)}
						<tr class="group">
							<th class="group-hover:bg-base-200 z-10 py-0" title={task.name}>
								<div class="flex items-center justify-between">
									{task.name.slice(0, MAX_NAME_LENGTH)}{task.name.length > MAX_NAME_LENGTH
										? '...'
										: ''}
									{#if task.isFavourite}
										<div class="mask mask-star-2 bg-base-content/30 h-3 w-3"></div>
									{/if}
								</div>
							</th>
							{#each task.times as time, timeIndex (getTimeId(time))}
								<td class="group-hover:bg-base-200 p-1">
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
											class="bg-base-100 border-base-content/20 rounded-box absolute top-6 left-1/2 z-20 hidden w-fit -translate-x-1/2 border p-2 text-center whitespace-nowrap peer-focus:block"
										>
											{formatTime($form.tasks[taskIndex].times[timeIndex].minutes) ||
												'Okänt format'}
										</div>

										{#if $errors.tasks?.[taskIndex]?.times?.[timeIndex]?.minutes}
											<div class="text-error absolute top-4 left-1/2 -translate-x-1/2">Error</div>
										{/if}
									</div>
								</td>
							{/each}

							<td
								class="group-hover:bg-base-200 bg-base-100 right-0 left-0 z-20 w-16 py-1 sm:sticky"
							>
								<div>
									<button
										onclick={async () => {
											// If data exists, show confirmation dialog
											if (dataExists) {
												pushState('', { removeTaskDialog: task });
												return;
											}
											await removeTask(task.id);
										}}
										type="button"
										class="btn btn-ghost btn-sm btn-square"
									>
										<X />
									</button>
								</div>
							</td></tr
						>
					{/each}

					<!-- add a table row for totals -->
					<tr>
						<th class="z-10 py-4 font-normal">Summa</th>
						{#each $form.tasks[0]?.times as time (getTimeId(time))}
							<td class="p-1">
								<div class="flex w-full flex-col items-center text-center font-normal">
									<p class="text-base-content">
										{getTotalForDate(time.date, $form.tasks)}
									</p>
								</div>
							</td>
						{/each}
						<td class="bg-base-100 right-0 left-0 sm:sticky"></td>
					</tr>
				{:else}
					<tr>
						<td class="text-center" colspan={MIN_COLS}>
							<div class="flex h-32 flex-col items-center justify-center gap-2 px-4">
								{#if USE_QUOTES}
									{@const quote = getRandomQuote(currentDate.toString())}
									<blockquote class="flex flex-col items-end gap-2">
										<p>"{quote.text}"</p>
										<footer class="text-sm italic">- {quote.author}</footer>
									</blockquote>
								{:else}
									<p class="text-lg">Inga uppgifter tillagda</p>
								{/if}
							</div>
						</td>
					</tr>
				{/if}
			</tbody>
		</table>
	</div>

	<div class="flex justify-between">
		{#if $form.tasks.length > 0}
			<div class="flex flex-col items-baseline gap-2 sm:flex-row">
				<button
					disabled={$delayed}
					type="submit"
					class="btn btn-primary btn-sm sm:btn-md mt-4 w-fit sm:w-36"
				>
					{#if $delayed}
						Sparar
						<span class="loading loading-spinner loading-xs sm:loading-md"></span>
					{:else}
						Spara
					{/if}
				</button>
				<div class="text-base-content/50 hidden items-center gap-1 sm:flex">
					Senast sparad: <DateAnimate date={lastSave} />
				</div>
			</div>
			<div class="mt-4 flex gap-2">
				<TimesExport tasks={$form.tasks} {currentDate} />
				<CsvTimesImport
					tasks={$form.tasks}
					onsubmit={(rows) => {
						rows.forEach((row) => {
							const taskIndex = $form.tasks.findIndex((task) => task.id === row.taskId);
							if (taskIndex === -1) return;
							row.times.forEach((time) => {
								if (time.minutes === '00:00') return;

								const timeIndex = $form.tasks[taskIndex].times.findIndex((t) =>
									t.date.startsWith(time.date)
								);
								if (timeIndex === -1) return;

								$form.tasks[taskIndex].times[timeIndex].minutes = time.minutes;
							});
						});
					}}
				/>
			</div>
		{:else}
			<button formaction="?/copyMonths" type="submit" class="btn btn-success mt-4"
				>Kopiera uppgifter från tidigare månad</button
			>
		{/if}
	</div>
	<div class="text-base-content/50 flex items-center gap-1 text-sm sm:hidden">
		Senast sparad: <DateAnimate date={lastSave} />
	</div>
</form>

<dialog
	bind:this={removeTaskDialog}
	open={page.state.removeTaskDialog !== undefined}
	onclose={() => {
		history.back();
	}}
	onclick={(e) => {
		if (e.target === removeTaskDialog) {
			removeTaskDialog.close();
		}
	}}
	class="modal"
>
	<div class="modal-box flex flex-col gap-2">
		<h3 class="text-lg font-bold">Ta bort uppgift - {page.state.removeTaskDialog?.name}</h3>
		<p>
			Den här uppgiften har rapporterad tid denna månad. Om du tar bort uppgiften försvinner all
			rapporterad tid.
		</p>
		<p class="underline">Är du säker på att du vill ta bort uppgiften?</p>

		<div class="modal-action mt-2 flex justify-between">
			<button
				onclick={async () => {
					if (!page.state.removeTaskDialog?.id) return;
					await removeTask(page.state.removeTaskDialog?.id);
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

<style>
	th:not(:last-child),
	td:not(:last-child) {
		border-right: var(--border) solid color-mix(in oklch, var(--color-base-content) 5%, #0000);
	}
</style>
