<script lang="ts">
	import { ArrowRight, ArrowLeft } from 'phosphor-svelte';
	import ChartDataLabels, { type Context as DatalabelContext } from 'chartjs-plugin-datalabels';
	// import Holidays from 'date-holidays';
	import Holidays from 'date-holidays';
	import ChartAnnotation, { type EventContext } from 'chartjs-plugin-annotation';
	import { goto } from '$app/navigation';
	import { DAYS, TIMEZONE } from '$lib';
	import { getNumberParam, getParam, setParam } from '$lib/params.js';
	import { today } from '@internationalized/date';
	import type { UserView, TaskView } from '$lib/api/index.js';

	import {
		Chart,
		BarController,
		CategoryScale,
		LinearScale,
		BarElement,
		Tooltip,
		Legend
	} from 'chart.js';
	import GuideDialog from '$lib/components/GuideDialog.svelte';
	import { statisticsManual } from '$lib/manuals/statisticsManual.js';
	// Register only the components you need

	// constants
	const MONTHS_IN_YEAR: number = 12;
	const MONTH_ABBREVIATION_LENGTH = 3;
	const DASH_LENGTH = 6;
	const SPACE_BETWEEN_DASHES = 4;
	const BORDER_DASH_CONFIG = [DASH_LENGTH, SPACE_BETWEEN_DASHES]; // line consists of dashes for 6 px, with 4 px between each dash
	const FLOATING_LABEL_ADJUSTMENT = 10; // Label attached to the line
	const HOURS_PER_DAY = 8;
	const MINIMUM_QUOTA_DESKTOP = 16;
	const MINIMUM_QUOTA_PHONE = 10;
	const DESKTOP_OFFSET = 25;
	const MOBILE_OFFSET = 20;
	const MOBILE_FACTOR = 5;
	const DEFAULT_RATE = 100;

	Chart.register(
		BarController,
		CategoryScale,
		LinearScale,
		BarElement,
		Tooltip,
		Legend,
		ChartAnnotation,
		ChartDataLabels
	); // Register plugins

	// types of alignments for labels in chart
	type Align = 'start' | 'end' | 'center' | 'left' | 'right';

	type Holiday = {
		date: string;
		start: Date;
		end: Date;
		name: string;
		type: string;
	};

	let { data } = $props();
	let theme = $derived(data.theme.current);
	const profile = data.profile;
	const startDate: Date = new Date(profile.startDate ?? Date.now());

	let employmentPercentage: number = $derived.by(() => {
		const percentage = Number(profile.employmentPercentage);
		if (isNaN(percentage)) {
			// if the user does not have a employment rate, set default 100
			return DEFAULT_RATE;
		}
		return percentage;
	});
	let year = $derived(getNumberParam('year', today(TIMEZONE).year));

	let selectedTaskId = $derived(getParam('taskId')); // taskId from URL
	let selectedUserId = $derived(getParam('userId')); // userId from URL

	let hoursPerMonth: number[] = $derived(data.times_list?.map((timeObj) => timeObj.totalTimeHours));
	let maxHours = $derived(Math.max(...hoursPerMonth));
	let selectedTask = $derived(data.tasks.find((task: TaskView) => task.id === selectedTaskId));
	let selectedUser = $derived(data.users.find((user: UserView) => user.id === selectedUserId));

	// Sort list based on the task names or user liuId
	let sortedTasks = $derived(
		data.tasks.slice().sort((a: TaskView, b: TaskView) => a.name.localeCompare(b.name))
	);
	let sortedUsers = $derived(
		data.users.slice().sort((a: UserView, b: UserView) => a.liuId.localeCompare(b.liuId))
	);

	let canvasVertical = $state() as HTMLCanvasElement; // HTML element
	let canvasHorizontal = $state() as HTMLCanvasElement; // HTML element

	let verticalChart: Chart | null = null; // chart starts with null-value
	let horizontalChart: Chart | null = null; // chart that is shown on desktop

	let linePosX = $state(0); //expected work line x-coordinate
	let linePosY = $state(0); //expected work line y-coordinate

	let showLine = $derived(selectedTaskId === null); // Line showing expected work time

	let expectedWork: number = $state(0); // total expected work for a year
	let diffTimeMonths: number[] = $state([]); // "diff-tid" sum of working time of work outside working hours
	const workingMonths: number = (() => {
		// check if the month is before/after the users startDate
		let monthList: number = 0;
		for (let i = 0; i < MONTHS_IN_YEAR; i++) {
			const targetMonth = new Date(year, i);
			if (targetMonth > startDate) {
				// do not count with the month the user started working
				monthList++;
			}
		}
		return monthList;
	})();

	// "övertid/mertid" extra work registered by employees
	let extraTimeMonths: number[] = $derived(diffTimeMonths.map((num) => (num < 0 ? 0 : num))); // only store the extra hours worked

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

	const hd = new Holidays('SE'); // Swedish holidays
	let redDays: Holiday[] = $state([]); // get red days for a specific year

	$effect(() => {
		const holidays = hd.getHolidays(year);
		// get red days (public holidays) for a specific year
		redDays = holidays.filter((day) => day.type === 'public');
	});

	/** Check if a specific day is a "red day" (public holiday) */
	function isNotRedDay(date: Date) {
		const formattedDate = date.toISOString().split('T')[0];
		return !redDays.some((redDay) => redDay.date.split(' ')[0] === formattedDate);
	}

	$effect(() => {
		// calculates the difference between expected working time and registered hours for a month
		const overTimeTemp = []; // Flex time for each month
		let expectedTimeTemp = 0; // total expected work time for a year
		for (let i = 0; i < MONTHS_IN_YEAR; i++) {
			const currentDate = new Date(year, i, 1); // 1 day of month
			const endDate = new Date(year, i + 1, 0); // last day of month
			let expectedTime = 0; //expected working time for a month
			let workingMonth: boolean = false;
			while (currentDate <= endDate) {
				if (
					currentDate.getDay() !== DAYS.SUNDAY &&
					currentDate.getDay() !== DAYS.SATURDAY &&
					isNotRedDay(currentDate) &&
					currentDate >= startDate // the user have started working
				) {
					// if it is not saturday or sunday
					expectedTime += HOURS_PER_DAY;
					workingMonth = true;
				}
				currentDate.setDate(currentDate.getDate() + 1);
			}
			expectedTimeTemp += expectedTime;
			if (workingMonth) {
				overTimeTemp.push(hoursPerMonth[i] - expectedTime); // calculate flex time
			} else {
				overTimeTemp.push(0); // month is before startDate
			}
		}
		expectedWork = expectedTimeTemp;
		diffTimeMonths = overTimeTemp;
	});

	/** Get line position of the "Expected work" line in the Chart */
	function getLinePosition(context: EventContext) {
		// updates the variables that keep track of the position of the expected work line
		const { x2, y2 } = context.element;
		linePosX = x2;
		linePosY = y2;
	}
	/** Draw the extension to the "Expected work" line that exceeds the diagram */
	function drawExtraLine(context: EventContext) {
		const LINE_LENGTH = 50;
		// Extends the line that shows expected work outside the diagram
		if (showLine) {
			const ctx = context.chart.ctx;
			const { x, y, options } = context.element;
			ctx.save();
			ctx.lineWidth = typeof options.borderWidth === 'number' ? options.borderWidth : 1;
			ctx.strokeStyle = typeof options.borderColor === 'string' ? options.borderColor : '#000';
			ctx.lineDashOffset =
				typeof options.borderDashOffset === 'number' ? options.borderDashOffset : 0;
			ctx.setLineDash(BORDER_DASH_CONFIG);
			ctx.beginPath();

			ctx.moveTo(x, y); // end point for annotation line
			ctx.lineTo(x, y + LINE_LENGTH);
			ctx.stroke();
			ctx.restore();
		}
		return true;
	}
	// Declare all the colors used in the charts
	let color_primary = '';
	let color_base = '';
	let color_base_content = '';
	let color_primary_content = '';
	let color_success = '';
	let color_error = '';

	/* Update the colors used in the charts when theme changes or new chart is created */
	function updateColors() {
		color_primary = getComputedStyle(document.documentElement)
			.getPropertyValue('--color-primary')
			.trim();
		color_base = getComputedStyle(document.documentElement)
			.getPropertyValue('--color-base-400')
			.trim();
		color_base_content = getComputedStyle(document.documentElement)
			.getPropertyValue('--color-neutral-content')
			.trim();
		color_primary_content = getComputedStyle(document.documentElement)
			.getPropertyValue('--color-primary-content')
			.trim();
		color_success = getComputedStyle(document.documentElement)
			.getPropertyValue('--color-success')
			.trim();
		color_error = getComputedStyle(document.documentElement)
			.getPropertyValue('--color-error')
			.trim();
	}

	/* Returns properties for the datasets in the mobile and desktop charts */
	function getDatasets() {
		return [
			{
				label: 'Arbetade timmar',
				data: hoursPerMonth,
				backgroundColor: color_primary,
				borderColor: color_base,
				borderWidth: 1,
				borderRadius: 15
			}
		];
	}

	/* Returns font properties for mobile and desktop charts */
	function getFontSetting() {
		return {
			family: 'korolev',
			weight: 700,
			size: MONTHS_IN_YEAR
		};
	}

	/* Returns a function that decides the alignment of labels based on the size of a specific bar */
	function getDynamicAlignment(
		minimum_quota: number,
		{ smallAlign, largeAlign }: { smallAlign: Align; largeAlign: Align }
	) {
		return function (context: DatalabelContext) {
			// align labels different based on size of bar
			const value = context.dataset.data[context.dataIndex];
			if (typeof value === 'number') {
				const quota = maxHours / value;
				if (value === null || quota >= minimum_quota || value === 0) {
					return smallAlign; // if small value, put label to the right of the bar
				}
			}
			return largeAlign; // otherwise, put label inside bar
		};
	}

	/* Returns a function that decides the offset of labels based on the size of a specific bar */
	function getDymanicOffset(minimum_quota: number, isMobile: boolean) {
		return function (context: DatalabelContext) {
			const value = context.dataset.data[context.dataIndex]; // value of bar
			if (typeof value === 'number') {
				const quota = maxHours / value;
				if (value === null || quota >= minimum_quota || value === 0) {
					if (isMobile) {
						const extraOffset: number = value.toString().length; // make offset bigger based on how big the value is
						return MOBILE_OFFSET + MOBILE_FACTOR * extraOffset; // if small value, move label to avoid overlapping
					}
					return DESKTOP_OFFSET;
				}
			}
			return 0; // return 0 to signal that something is wrong
		};
	}

	/* Returns a function that decides the label that shows the time difference for a specific bar */
	function getDifferenceLabel() {
		// the function does not work if value is not a parameter in the function even though it is not used
		return function (value: number, context: DatalabelContext) {
			const index = context.dataIndex;
			const difference = diffTimeMonths[index];
			if (difference > 0) {
				return `+ ${difference}`;
			}
			return difference;
		};
	}

	/* Returns a function that decides the labelcolor for a specific bar based on if the value is positive or negative */
	function getDifferenceColor() {
		return function (context: DatalabelContext) {
			const index = context.dataIndex;
			const time = diffTimeMonths[index];
			if (time >= 0) return color_success;
			return color_error;
		};
	}

	/* Returns some annotations-line settings that is used for both mobile and desktop view*/
	function defaultLineSettings(isMobile: boolean) {
		let linePlacement = {};
		const maxValue: number = Math.max(...hoursPerMonth) + FLOATING_LABEL_ADJUSTMENT;
		const lineValue = ((employmentPercentage / DEFAULT_RATE) * expectedWork) / workingMonths;
		if (lineValue > maxValue) {
			showLine = false; // othervise the text will be displayed outside the chart
		}
		if (isMobile) {
			linePlacement = { xMin: lineValue, xMax: lineValue };
		} else {
			linePlacement = { yMin: lineValue, yMax: lineValue };
		}
		return {
			...linePlacement,
			type: 'line',
			borderDash: BORDER_DASH_CONFIG,

			borderColor: color_primary_content,
			borderWidth: 2,
			display: showLine
		} as const;
	}

	$effect(() => {
		if (theme) {
			// Update colors when theme changes
			updateColors();
		}

		verticalChart = new Chart(canvasVertical, {
			type: 'bar',
			data: {
				labels: months,
				datasets: getDatasets()
			},
			options: {
				maintainAspectRatio: false,
				responsive: true,
				indexAxis: 'y',
				layout: {
					padding: {
						bottom: 70
					}
				},
				scales: {
					x: {
						suggestedMax: Math.max(...hoursPerMonth) + 1,
						grid: {
							display: false // remove vertical background lines
						},
						beginAtZero: true,
						ticks: {
							color: color_primary_content
						}
					},
					y: {
						grid: {
							display: false // remove horizontal background lines
						},
						ticks: {
							display: true, // Hide labels on y-axis
							color: color_primary_content
						},
						beginAtZero: true
					}
				},
				plugins: {
					legend: {
						display: false
					},
					datalabels: {
						font: getFontSetting(),

						labels: {
							name: {
								anchor: 'end',
								color: color_primary_content,
								align: getDynamicAlignment(MINIMUM_QUOTA_PHONE, {
									smallAlign: 'right',
									largeAlign: 'left'
								}),
								offset: 5,
								formatter: function (value) {
									return `${value} h`;
								}
							},
							value: {
								anchor: 'end',
								align: 'end',
								offset: getDymanicOffset(MINIMUM_QUOTA_PHONE, true),
								formatter: getDifferenceLabel(),
								color: getDifferenceColor(),
								font: {
									weight: 'bold',
									family: 'korolev'
								}
							}
						}
					},

					annotation: {
						clip: false,
						annotations: {
							line1: {
								...defaultLineSettings(true),
								beforeDraw: drawExtraLine,
								label: {
									content: 'Förväntad arbetstid',
									display: showLine,
									position: 'start',
									yAdjust: 80, // place label below chart
									color: color_base_content,
									backgroundColor: color_base,
									font: {
										family: 'korolev',
										weight: 500
									}
								}
							}
						}
					}
				}
			},
			plugins: [ChartDataLabels, ChartAnnotation]
		});
		return () => {
			if (verticalChart !== null) {
				verticalChart.destroy(); // do cleanup
			}
		};
	});

	$effect(() => {
		if (theme) {
			updateColors();
		}
		horizontalChart = new Chart(canvasHorizontal, {
			type: 'bar',
			data: {
				labels: months,
				datasets: getDatasets()
			},
			options: {
				maintainAspectRatio: false,
				responsive: true,
				indexAxis: 'x',
				scales: {
					x: {
						grid: {
							display: false // remove vertical background lines
						},
						beginAtZero: true,
						ticks: {
							color: color_primary_content,
							font: {
								family: 'korolev',
								weight: 500
							}
						}
					},
					y: {
						display: true,
						beginAtZero: true,
						suggestedMax: Math.max(...hoursPerMonth) + 1,
						ticks: {
							color: color_primary_content
						}
					}
				},
				plugins: {
					legend: {
						display: false
					},
					datalabels: {
						font: getFontSetting(),
						labels: {
							name: {
								anchor: 'end',
								align: getDynamicAlignment(MINIMUM_QUOTA_DESKTOP, {
									smallAlign: 'end',
									largeAlign: 'start'
								}),
								offset: 5,
								color: color_primary_content,
								formatter: function (value) {
									return `${value} h`;
								}
							},
							value: {
								anchor: 'end',
								align: 'end',
								offset: getDymanicOffset(MINIMUM_QUOTA_DESKTOP, false),
								formatter: getDifferenceLabel(),
								color: getDifferenceColor(),
								font: {
									weight: 'bold',
									family: 'korolev'
								}
							}
						}
					},

					annotation: {
						clip: false,
						beforeDraw: getLinePosition,
						annotations: {
							line1: defaultLineSettings(false)
						}
					}
				}
			},
			plugins: [ChartDataLabels, ChartAnnotation]
		});
		return () => {
			if (horizontalChart !== null) {
				horizontalChart.destroy(); // do cleanup
			}
		};
	});
</script>

<svelte:head>
	<title>Min statistik</title>
</svelte:head>
<div class="flex flex-col gap-4">
	<div class="tooltip flex items-center gap-4">
		<h1 class="text-2xl font-bold">Min statistik</h1>
		<div
			class="tooltip tooltip-bottom z-50 hidden items-center gap-4 sm:flex"
			data-tip="Öppna manual."
		>
			<GuideDialog pages={statisticsManual} />
		</div>
	</div>
	<div class="relative flex items-center gap-4">
		<!-- Uppgifter -->
		<div class="flex w-[180px] flex-col gap-1">
			<p class="font font-light">Uppgifter</p>
			<select
				class="select select-primary w-full justify-center"
				bind:value={selectedTaskId}
				onchange={() => {
					goto(setParam('taskId', selectedTaskId));
				}}
			>
				{#if selectedTask}
					<option value={selectedTaskId} selected>{selectedTask.name}</option>
					<option value={null}>Alla uppgifter</option>
				{:else}
					<option value={null} selected>Alla uppgifter</option>
				{/if}
				{#each sortedTasks as task (task.id)}
					<!-- Do not show duplicates when a task has been selected -->
					{#if task.id !== selectedTaskId}
						<option value={task.id}>{task.name}</option>
					{/if}
				{/each}
			</select>
		</div>
		<!-- Användare -->
		{#if data.session.role === 'Admin'}
			<div class="flex w-[180px] flex-col gap-1">
				<p class="font font-light">Användare</p>
				<select
					class="select select-primary w-full justify-center"
					bind:value={selectedUserId}
					onchange={() => {
						goto(setParam('userId', selectedUserId));
					}}
				>
					{#if selectedUser}
						<option value={selectedUserId} selected>{selectedUser.liuId}</option>
						<option value={null}>Alla användare</option>
					{:else}
						<option value={null} selected>Alla användare</option>
					{/if}
					{#each sortedUsers as user (user.id)}
						<!-- Do not show duplicates when a task has been selected -->
						{#if user.id !== selectedUserId}
							<option value={user.id}>
								{user.liuId}
							</option>
						{/if}
					{/each}
				</select>
			</div>
		{/if}
		<!-- Sysselsättningsgrad -->
		<div class="flex flex-col justify-start gap-1">
			<p class="font font-light">Sysselsättningsgrad</p>
			<p>{employmentPercentage} %</p>
		</div>
		<div class="flex flex-col justify-start gap-1">
			<p class="font font-light">Startdatum</p>
			<p>{startDate.toLocaleDateString('sv-SE') ?? 'Välj startdatum i profilen'}</p>
		</div>
	</div>
	<div class="z-21 relative flex items-center gap-2">
		<h1 class="text-2xl">{year}</h1>
		<div class="tooltip tooltip-bottom z-22" data-tip="Föregående år">
			<a class="btn btn-square" href={setParam('year', year - 1)}>
				<ArrowLeft size="16" />
			</a>
		</div>
		<div class="tooltip tooltip-bottom z-22" data-tip="Nästa år">
			<a class="btn btn-square" href={setParam('year', year + 1)}>
				<ArrowRight size="16" />
			</a>
		</div>
	</div>

	<!-- Vertical barchart for desktop, horizontal for mobile -->
	<div class="flex w-full flex-col items-center justify-between overflow-visible">
		<div
			class="chart-container z-11 h-176 relative flex w-full items-center justify-center sm:hidden"
		>
			<!-- Desktop -->
			<canvas bind:this={canvasVertical} bind:this={canvasVertical}></canvas>
		</div>
		<div
			class="chart-container content-box z-11 h-146 relative hidden w-full items-center justify-center pb-10 sm:flex"
		>
			<!-- Mobile -->
			<canvas bind:this={canvasHorizontal} bind:this={canvasHorizontal}></canvas>
			{#if showLine}
				<div
					class="absolute flex justify-center text-wrap break-words lg:text-nowrap"
					style="top: {linePosY - FLOATING_LABEL_ADJUSTMENT}px; left: {linePosX +
						FLOATING_LABEL_ADJUSTMENT}px;"
				>
					<h2>Förväntad arbetstid</h2>
				</div>
			{/if}
		</div>

		<!--Summary of work and flex hours-->
		<div class="w-full p-1">
			<div class="p. flex w-full items-center justify-between">
				<h2 class="font font-bold">Antal arbetade timmar:</h2>
				<p>{hoursPerMonth.reduce((sum, current) => sum + current, 0)}</p>
				<!-- summera timmarna i listan -->
			</div>
			<div class="flex justify-between">
				<h2 class="font font-bold">Difftid:</h2>
				<p>{diffTimeMonths.reduce((sum, current) => sum + current, 0).toFixed(1)}</p>
			</div>
		</div>
	</div>
	{#if selectedTaskId === null}
		<!-- if all tasks are selected -->
		<div class="border-t pt-10 align-middle text-xl font-bold">
			<h2>Acumulerad diff-, över- och mertid</h2>
		</div>

		<!--Table for showing summary of data for desktop-->
		<div
			class=" rounded-box border-base-content bg-base-600 hidden overflow-x-auto border sm:block"
		>
			<table class="table">
				<thead class="bg-primary/50 text-primary-content text-center">
					<tr class="z-20">
						<th class="text-base-content z-10 rounded-tl-lg border-b text-center"></th>
						{#each months as month (month)}
							<th class="border-b">{month.substring(0, MONTH_ABBREVIATION_LENGTH)}</th>
						{/each}
						<th class="rounded-tr-lg border-b">Totalt</th>
					</tr>
				</thead>
				<tbody>
					<tr class="h-12">
						<th class="bg-primary/50 z-10 border-b text-center font-normal">Difftid</th>
						{#each diffTimeMonths as time, i (i)}
							<td class="border-b text-center">{time}</td>
						{/each}
						<td class="bg-primary/10 border-b text-center"
							>{diffTimeMonths.reduce((sum, current) => sum + current, 0)}</td
						>
					</tr>
					<tr class="h-12">
						{#if employmentPercentage === DEFAULT_RATE}
							<th class="bg-primary/50 z-10 rounded-bl-lg text-center font-normal">Övertid</th>
						{:else}
							<th class="bg-primary/50 z-10 text-center font-normal">Mertid</th>
						{/if}
						{#each extraTimeMonths as time, i (i)}
							<td class="text-center">{time}</td>
						{/each}
						<td class="bg-primary/10 text-center"
							>{extraTimeMonths.reduce((sum, current) => sum + current, 0)}</td
						>
					</tr>
				</tbody>
			</table>
		</div>

		<!--Table for showing summary of data for mobile-->
		<div class="rounded-box border-base-content bg-base-600 overflow-x-auto border sm:hidden">
			<table class="table-pin-cols table-pin-rows table-zebra table">
				<thead>
					<tr>
						<th class="bg-primary/50 text-base-content overflow-hidden rounded-tl-lg border-b"></th>
						<th class="bg-primary/50 text-base-content overflow-hidden border-b">Difftid</th>
						<th class="bg-primary/50 text-base-content overflow-hidden rounded-tr-lg border-b">
							{#if employmentPercentage === DEFAULT_RATE}
								Övertid
							{:else}
								Mertid
							{/if}
						</th>
					</tr>
				</thead>
				<tbody>
					{#each months as month, i (month)}
						<tr>
							<!-- 0% transparency needed for <tr> color to apply -->
							<th>{month}</th>
							<td>{diffTimeMonths[i]}</td>
							<td>{extraTimeMonths[i]}</td>
						</tr>
					{/each}
				</tbody>
				<tfoot>
					<tr class="bg-primary/30 text-accent-content">
						<th class="bg-primary/0">Totalt</th>
						<!-- 0% transparency needed for <tr> color to apply -->
						<td>{diffTimeMonths.reduce((sum, current) => sum + current, 0)}</td>
						<td>{extraTimeMonths.reduce((sum, current) => sum + current, 0)}</td>
					</tr>
				</tfoot>
			</table>
		</div>
	{/if}
</div>
