<script lang="ts">
	import { parseDate, CalendarDate, today } from '@internationalized/date';
	import { ArrowLeft, ArrowRight } from 'phosphor-svelte';
	import { superForm } from 'sveltekit-superforms';
	import SearchBox from '$lib/components/timeReport/AddTaskSearchBar.svelte';
	import { invalidateAll } from '$app/navigation';
	import { getRandomQuote } from '$lib/data/quotes';
	import type { TimeView, TaskView } from '$lib/api';
	import CsvTimesImport from '$lib/components/csv/TimesImport.svelte';
	import TimesExport from '$lib/components/csv/TimesExport.svelte';
	import { MINUTES } from '$lib';

	const USE_QUOTES = true;
	const MAX_NAME_LENGTH = 25;

	let { data } = $props();

	const { form, enhance, errors } = superForm(data.form, {
		dataType: 'json'
	});

	let currentDate = $state(parseDate(data.dateStart));

	$effect(() => {
		currentDate = parseDate(data.dateStart);
	});

	// Swedish short form of weekdays, Mån, Tis, Ons, Tor, Fre, Lör, Sön
	const MONTH_LENGTH = 3;
	const getDayText = (date: string) => {
		const d = new Date(date);
		const formatter = new Intl.DateTimeFormat('sv-SE', { weekday: 'short' });
		const parts = formatter.formatToParts(d);
		const day = parts.find((part) => part.type === 'weekday')?.value;
		return day?.slice(0, MONTH_LENGTH).toUpperCase();
	};

	const getDayNumber = (date: string) => date.split('T')[0].split('-')[2];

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

	const getTimeId = (time: TimeView) => `${time.taskId}-${time.userId}-${time.date}`;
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
		<div class="tooltip" data-tip="Nuvarande månad">
			<a href="/?date={today('Europe/Stockholm')}" class="btn join-item"> Idag </a>
		</div>
		<div class="tooltip" data-tip="Nästa månad">
			<a href="/?date={currentDate.add({ months: 1 })}" class="btn join-item"><ArrowRight /></a>
		</div>
	</div>
</div>

<form method="POST" use:enhance action="?/registerTimes">
	<div class="rounded-box border-base-content/5 bg-base-100 max-h-[75vh] overflow-x-auto border">
		<table class="table-pin-rows table-pin-cols table">
			<thead>
				<tr>
					<th class="z-10 py-2">
						<div class="flex w-40">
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

			<tbody>
				{#each $form.tasks as task, taskIndex (task.id)}
					<tr class="hover:bg-base-200">
						<th class="z-10 py-2" title={task.name}>
							{task.name.slice(0, MAX_NAME_LENGTH)}{task.name.length > MAX_NAME_LENGTH ? '...' : ''}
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

					<!-- If not tasks are added, show some quotes -->
				{:else}
					<tr>
						<td class="text-center">
							<div class="h-32 flex items-center justify-center flex-col gap-2">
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
				{/each}
			</tbody>
		</table>
	</div>

	<div class="flex justify-between">
		{#if $form.tasks.length > 0}
			<button type="submit" class="btn btn-primary mt-4">Spara ändringar</button>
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
</form>

<style>
	th:not(:last-child),
	td:not(:last-child) {
		border-right: var(--border) solid color-mix(in oklch, var(--color-base-content) 5%, #0000);
	}
</style>
