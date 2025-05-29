<script lang="ts">
	import { type TaskMonthView, schemas } from '$lib/api';
	import TimesExport from '$lib/components/csv/TimesExport.svelte';
	import CsvTimesImport from '$lib/components/csv/TimesImport.svelte';
	import type { TaskRow } from '$lib/components/csv/types';
	import GuideDialog from '$lib/components/guide/GuideDialog.svelte';
	import DateAnimate from '$lib/components/times/DateAnimate.svelte';
	import RandomQuote from '$lib/components/times/RandomQuote.svelte';
	import RemoveTask from '$lib/components/times/RemoveTask.svelte';
	import TaskSearch from '$lib/components/times/TaskSearch.svelte';
	import {
		formatTime,
		getDayNumber,
		getDayText,
		isWeekend,
		prettyDate,
		toNumberMinutes,
		toStringMinutes
	} from '$lib/components/times/utils.svelte';
	import { getParam, setParam } from '$lib/params.js';
	import { parseDate } from '@internationalized/date';
	import { ArrowCounterClockwise, ArrowLeft, ArrowRight, X } from 'phosphor-svelte';
	import { toast } from 'svelte-sonner';
	import { cubicInOut } from 'svelte/easing';
	import { fly } from 'svelte/transition';
	import { superForm } from 'sveltekit-superforms';
	import { twMerge } from 'tailwind-merge';

	const MAX_NAME_LENGTH = 25;
	const MIN_COLS = 2;

	let { data } = $props();

	let lastSave = $state(new Date());
	let taskRemover = $state() as RemoveTask;
	let addTaskSubmitter = $state() as HTMLButtonElement;
	let removeTaskSubmitter = $state() as HTMLButtonElement;

	let currentDate = $derived(parseDate(getParam('date', String(data.today))));
	let previousMonth = $derived(currentDate.subtract({ months: 1 }));
	let nextMonth = $derived(currentDate.add({ months: 1 }));

	// Form management using sveltekit-superforms, see documentation:
	// https://superforms.rocks/get-started#displaying-the-form
	// https://superforms.rocks/concepts/enhance
	// https://superforms.rocks/concepts/tainted
	// https://superforms.rocks/concepts/nested-data
	const { form, enhance, isTainted, tainted, submit, submitting } = superForm(data.form, {
		dataType: 'json',
		delayMs: 200,
		onResult: async ({ result }) => {
			if (result.type === 'success' || result.type === 'redirect') {
				lastSave = new Date();
				toast.success('Ändringarna har sparats i systemet');
			} else {
				toast.error('Något gick fel när ändringarna skulle sparas');
			}
		},
		taintedMessage: 'Du har osparade ändringar. Vill du verkligen lämna sidan?'
	});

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
</script>

<svelte:head>
	<title>Tidsredovisning</title>
</svelte:head>

<GuideDialog />
<!-- Header -->
<div class="flex items-center justify-between">
	<div class="tooltip flex items-center gap-4">
		<h1 class="text-2xl font-bold">Tidsredovisning</h1>
	</div>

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
				{#if data.today.compare(currentDate) !== 0}
					<div
						transition:fly={{ duration: 200, easing: cubicInOut, y: -5 }}
						class="btn btn-xs btn-primary absolute bottom-7 sm:bottom-8"
					>
						<ArrowCounterClockwise size="16" />
						<span class="font-mono"> Idag </span>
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
{#snippet hoverBox(minutes: string)}
	{@const formatted = formatTime(minutes)}
	<div
		class={[
			'bg-base-100 border-base-content/20 rounded-box absolute left-1/2 top-6 z-40 hidden -translate-x-1/2 whitespace-nowrap border p-2 py-1 peer-focus:block',
			formatted.value === '' && !formatted.error && '!hidden'
		]}
	>
		{#if formatted.error}
			Okänt format, skriv HH:MM
		{:else}
			{formatted.value ?? '00:00'}
		{/if}
	</div>
{/snippet}

<!-- svelte-ignore a11y_no_noninteractive_element_interactions -->
<form
	method="POST"
	use:enhance
	action="?/registerTimes"
	onkeydown={(e) => {
		if (e.key === 'Enter') e.preventDefault();
	}}
>
	<div
		class="rounded-box border-base-content/5 bg-base-100 max-h-[75vh] overflow-x-auto overflow-y-auto border"
	>
		<table class="table">
			<thead>
				<tr>
					<th class="bg-base-100 h-13 sticky left-0 top-0 z-30 py-2 sm:h-16">
						<div class="flex w-32 sm:w-40">
							<!-- Button with correct form action needed to submit the addTask event -->
							<button
								bind:this={addTaskSubmitter}
								aria-label="Add task"
								type="submit"
								formaction="?/addTask"
								class="hidden"
							></button>
							<TaskSearch
								onselect={async (task) => {
									if (isTainted()) submit();
									$form.taskId = task.id;
									submit(addTaskSubmitter);

									// check until $submitting === false
									while ($submitting) {
										await new Promise((resolve) => setTimeout(resolve, 1));
									}
								}}
								fetchTasks={async (search) => {
									const params = new URLSearchParams({
										search,
										year: String(currentDate.year),
										month: String(currentDate.month)
									});
									const response = await fetch(`/api/times/taskSearch?${params}`);
									// Parse and validate the output using Zod schema
									const tasks = await response.json();
									return schemas.TaskView.array().parse(tasks);
								}}
							/>
						</div>
					</th>
					{#each $form.tasks[0]?.times as time (time.id)}
						<td class="sticky top-0 z-20 px-0 py-2">
							<div
								class={[
									'flex w-full min-w-12 flex-col items-center text-center text-xs font-normal sm:text-sm',
									isWeekend(time.date) && 'text-error'
								]}
								title={time.date}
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
											onblur={() => {
												formatFormTime(taskIndex, timeIndex);
											}}
											onkeydown={(e) => {
												if (e.key === 'Enter') {
													e.preventDefault();
													formatFormTime(taskIndex, timeIndex);
												}
											}}
										/>

										{@render hoverBox($form.tasks[taskIndex].times[timeIndex].minutes)}
									</div>
								</td>
							{/each}

							<td class="group-hover:bg-base-200 bg-base-100 right-0 z-20 w-16 py-1 sm:sticky">
								<button
									onclick={() => taskRemover.queryRemove(task)}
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
				{:else}
					<!-- If no tasks are currently added -->
					<tr>
						<td class="text-center" colspan={MIN_COLS}>
							<div class="flex h-[77px] flex-col items-center justify-center gap-2 px-4">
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
					disabled={$submitting || errorExists || !isTainted($tainted)}
					type="submit"
					class="btn btn-primary btn-sm sm:btn-md mt-4 w-28 sm:w-36"
				>
					{#if $submitting}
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
			<button formaction="?/copyMonths" type="submit" class="btn btn-sm sm:btn-md btn-success mt-4"
				>Kopiera uppgifter från tidigare månad</button
			>
		{/if}
	</div>
	<div class="text-base-content/50 flex items-center gap-1 text-sm sm:hidden">
		Senast sparad: <DateAnimate date={lastSave} />
	</div>

	<!-- Remove task button, needed to submit the removeTask event, belongs to RemoveTask below -->
	<!-- To remove a task, we set a taskId in the data and "press" this button -->
	<button
		bind:this={removeTaskSubmitter}
		aria-label="Remove task"
		type="submit"
		formaction="?/deleteTask"
		class="hidden"
	></button>
</form>
<!-- Remove task dialog -->
<RemoveTask
	bind:this={taskRemover}
	onRemove={(task) => {
		if (isTainted()) submit();
		$form.taskId = task.id;
		submit(removeTaskSubmitter);
	}}
/>

<style>
	th:not(:last-child),
	td:not(:last-child) {
		border-right: var(--border) solid color-mix(in oklch, var(--color-base-content) 5%, #0000);
	}

	th,
	td {
		background-color: var(--color-base-100);
	}
</style>
