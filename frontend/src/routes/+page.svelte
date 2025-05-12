<script lang="ts">
	import { CalendarDate, parseDate, today } from '@internationalized/date';
	import { ArrowCounterClockwise, ArrowLeft, ArrowRight, X } from 'phosphor-svelte';
	import { superForm } from 'sveltekit-superforms';
	import SearchBox from '$lib/components/times/TaskSearch.svelte';
	import { invalidateAll } from '$app/navigation';
	import type { TaskMonthView, TaskView } from '$lib/api';
	import CsvTimesImport from '$lib/components/csv/TimesImport.svelte';
	import TimesExport from '$lib/components/csv/TimesExport.svelte';
	import { TIMEZONE } from '$lib';
	import DateAnimate from '$lib/components/times/DateAnimate.svelte';
	import { getParam, setParam } from '$lib/params/client';
	import { twMerge } from 'tailwind-merge';
	import RandomQuote from '$lib/components/times/RandomQuote.svelte';
	import {
		formatTime,
		getDayNumber,
		getDayText,
		getMonth,
		isWeekend,
		toNumberMinutes,
		toStringMinutes
	} from '$lib/components/times/utils.svelte.js';
	import type { TaskRow } from '$lib/types.js';
	import RemoveTask, { setRemoveTask } from '$lib/components/times/RemoveTask.svelte';
	import { toast } from 'svelte-sonner';
	import { fly } from 'svelte/transition';
	import { cubicInOut } from 'svelte/easing';

	const MAX_NAME_LENGTH = 25;
	const MIN_COLS = 2;

	let lastSave = $state(new Date());

	let { data } = $props();

	const { form, enhance, delayed, isTainted, tainted } = superForm(data.form, {
		dataType: 'json',
		delayMs: 200,
		onResult: async ({ result }) => {
			lastSave = new Date();
			if (result.type === 'success' || result.type === 'redirect') {
				toast.success('Ändringarna har sparats i systemet');
			} else {
				toast.error('Något gick fel när tiderna skulle sparas');
			}
		},

		taintedMessage: 'Du har osparade ändringar. Vill du verkligen lämna sidan?'
	});

	let todayDate = $derived(today(TIMEZONE));
	let currentDate = $derived(parseDate(getParam('date', todayDate.toString())));
	let previousMonth = $derived(currentDate.subtract({ months: 1 }));
	let nextMonth = $derived(currentDate.add({ months: 1 }));

	let errorExists = $derived(
		$form.tasks.some((task) => task.times.some((time) => formatTime(time.minutes).error))
	);

	const getTotalForDate = (date: string, tasks: TaskMonthView[]) => {
		const total = tasks.reduce((acc, task) => {
			const time = task.times.find((t) => t.date.startsWith(date));
			if (time) {
				return acc + toNumberMinutes(time.minutes);
			}
			return acc;
		}, 0);

		const time = toStringMinutes(total);
		if (time === '00:00') return '';
		return time;
	};

	const formatFormTime = (taskIndex: number, timeIndex: number) => {
		const time = $form.tasks[taskIndex].times[timeIndex].minutes;
		const formattedTime = formatTime(time);
		if (!formattedTime.error) {
			$form.tasks[taskIndex].times[timeIndex].minutes = formattedTime.value;
		}
	};

	const handleCSVImport = (rows: TaskRow[]) => {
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

	const prettyDate = (date: CalendarDate) => `${getMonth(date).slice(0, 3)}`;
</script>

<svelte:head>
	<title>Tidsredovisning</title>
</svelte:head>

<!-- Header -->
<div class="flex items-center justify-between">
	<h1 class="text-2xl font-bold">Tidsredovisning</h1>
	<div class="flex flex-row items-end gap-2">
		<div class="join font-mono">
			<a
				href={setParam('date', String(previousMonth))}
				class="btn join-item btn-sm sm:btn-md px-1 font-normal sm:px-3"
				><ArrowLeft />

				{prettyDate(previousMonth)}
			</a>
			<a
				href={setParam('date', null)}
				class="join-item btn btn-sm sm:btn-md relative px-1 font-bold sm:px-3"
			>
				{prettyDate(currentDate)}
				{currentDate.year}
				{#if todayDate.compare(currentDate) !== 0}
					<div
						transition:fly={{ duration: 200, easing: cubicInOut, y: -5 }}
						class="btn btn-xs btn-primary absolute bottom-7 sm:bottom-8"
					>
						<ArrowCounterClockwise size="16" />
						<span class="font-mono">
							Idag
							<!-- {getMonth(todayDate)}
						{todayDate.year} -->
						</span>
					</div>
				{/if}
			</a>
			<a
				href={setParam('date', String(nextMonth))}
				class="btn join-item btn-sm sm:btn-md px-1 font-normal sm:px-3"
			>
				{prettyDate(nextMonth)}
				<ArrowRight /></a
			>
		</div>
	</div>
</div>

<!-- Hovers under inputs -->
{#snippet hoverBox(taskIndex: number, timeIndex: number)}
	<div
		class="bg-base-100 border-base-content/20 rounded-box absolute left-1/2 top-6 z-40 hidden w-fit -translate-x-1/2 whitespace-nowrap border p-2 text-center peer-focus:block"
	>
		{#if formatTime($form.tasks[taskIndex].times[timeIndex].minutes).error}
			Okänt format, skriv HH:MM
		{:else}
			{formatTime($form.tasks[taskIndex].times[timeIndex].minutes).value ?? '00:00'}
		{/if}
	</div>
{/snippet}

<!-- svelte-ignore a11y_no_noninteractive_element_interactions -->
<form
	method="POST"
	use:enhance
	action="?/registerTimes"
	onkeydown={(e) => {
		if (e.key === 'Enter') {
			e.preventDefault();
		}
	}}
>
	<div
		class="rounded-box border-base-content/5 bg-base-100 max-h-[75vh] overflow-x-auto overflow-y-auto border"
	>
		<table class=" table">
			<thead>
				<tr>
					<th class="bg-base-100 h-13 sticky left-0 top-0 z-30 py-2 sm:h-16">
						<div class="flex w-32 sm:w-40">
							<SearchBox
								onselect={addTask}
								selectedTaskIds={$form.tasks.map((task) => task.id)}
								{currentDate}
							/>
						</div>
					</th>
					{#each $form.tasks[0]?.times as time (time.id)}
						<td class="sticky top-0 z-20 px-0 py-2">
							<div
								class="flex w-full min-w-12 flex-col items-center text-center text-xs font-normal sm:text-sm"
								class:text-error={isWeekend(time.date)}
							>
								<div>{getDayText(time.date)}</div>
								<div class="text-base-content text-xs sm:text-sm">{getDayNumber(time.date)}</div>
							</div>
						</td>
					{/each}
					<td class="bg-base-100 right-0 top-0 z-30 w-16 sm:sticky"></td>
				</tr>
			</thead>

			<tbody>
				{#if $form.tasks.length > 0}
					{#each $form.tasks as task, taskIndex (task.id)}
						<tr class="group">
							<th class="group-hover:bg-base-200 sticky left-0 z-20 py-0" title={task.name}>
								<a href="/tasks/{task.id}" class="link flex items-center justify-between truncate">
									{task.name.slice(0, MAX_NAME_LENGTH)}
									{#if task.isFavourite}
										<div class="mask mask-star-2 bg-base-content/30 h-3 w-3"></div>
									{/if}
								</a>
							</th>
							{#each task.times as time, timeIndex (time.id)}
								<td
									class={[
										'group-hover:bg-base-200 p-1 transition-colors duration-150 ease-in-out',
										// If the task has been changed, color it yellow
										// if the task has error, color it red
										twMerge(
											isTainted($tainted?.tasks?.[taskIndex]?.times?.[timeIndex]?.minutes) &&
												'!bg-warning/40',
											formatTime($form.tasks[taskIndex].times[timeIndex].minutes).error &&
												'!bg-error'
										)
									]}
								>
									<div class="relative">
										<input
											name="time"
											class="peer w-full rounded-none text-center outline-0"
											autocomplete="off"
											bind:value={$form.tasks[taskIndex].times[timeIndex].minutes}
											onblur={() => formatFormTime(taskIndex, timeIndex)}
											onkeydown={(e) => {
												if (e.key === 'Enter') {
													e.preventDefault();
													formatFormTime(taskIndex, timeIndex);
												}
											}}
										/>

										{@render hoverBox(taskIndex, timeIndex)}
									</div>
								</td>
							{/each}

							<td class="group-hover:bg-base-200 bg-base-100 right-0 z-20 w-16 py-1 sm:sticky">
								<button
									onclick={() => {
										setRemoveTask(task);
									}}
									type="button"
									class="btn btn-ghost btn-sm btn-square"
								>
									<X />
								</button>
							</td></tr
						>
					{/each}

					<!-- add a table row for totals -->
					<tr>
						<th class="sticky bottom-0 left-0 z-30 py-4 font-normal">Summa</th>
						{#each $form.tasks[0]?.times as time (time.id)}
							<td class="sticky bottom-0 z-20 p-1">
								<div
									class="text-base-content flex w-full flex-col items-center text-center font-normal"
								>
									{getTotalForDate(time.date, $form.tasks)}
								</div>
							</td>
						{/each}
						<td class="bg-base-100 bottom-0 right-0 sm:sticky"></td>
					</tr>
					<!-- If no tasks are currently added -->
				{:else}
					<tr>
						<td class="text-center" colspan={MIN_COLS}>
							<div class="flex h-32 flex-col items-center justify-center gap-2 px-4">
								<RandomQuote seed={currentDate.toString()} />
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
					disabled={$delayed || errorExists || !isTainted($tainted)}
					type="submit"
					class="btn btn-primary btn-sm sm:btn-md mt-4 w-fit sm:w-36"
				>
					{#if $delayed}
						Sparar
						<span class="loading loading-spinner loading-xs sm:loading-md"></span>
					{:else if errorExists}
						Fel finns
					{:else if !isTainted($tainted)}
						Inga ändringar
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
				<CsvTimesImport tasks={$form.tasks} onsubmit={handleCSVImport} />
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

<!-- Remove task dialog -->
<RemoveTask {currentDate} />

<style>
	th:not(:last-child),
	td:not(:last-child) {
		border-right: var(--border) solid color-mix(in oklch, var(--color-base-content) 5%, #0000);
	}

	th,
	td {
		background-color: var(--color-base-100);
	}

	/* Make all edge cells sticky, so they will always be in the user view */
	/* thead th:first-child {
		position: sticky !important;
		left: 0 !important;
		top: 0 !important;
		z-index: 30 !important;
	}

	thead tr td:last-child {
		position: sticky !important;
		right: 0 !important;
		top: 0 !important;
		z-index: 30 !important;
	}

	thead td {
		position: sticky !important;
		top: 0 !important;
		z-index: 20 !important;
	} */
	/* Make left column sticky */
	/* tbody th {
		position: sticky !important;
		left: 0 !important;
		z-index: 10 !important;
	} */

	/* Make right column sticky */
	/* tbody td:last-child {
		position: sticky !important;
		right: 0 !important;
		z-index: 10 !important;
	} */

	/* Make bottom row (summa row) sticky */
	/* tbody tr:last-child th {
		position: sticky !important;
		bottom: 0 !important;
		left: 0 !important;
		z-index: 30 !important;
	}

	tbody tr:last-child td {
		position: sticky !important;
		bottom: 0 !important;
		z-index: 20 !important;
	}

	tbody tr:last-child td:last-child {
		position: sticky !important;
		right: 0 !important;
		bottom: 0 !important;
		z-index: 30 !important;
	} */
</style>
