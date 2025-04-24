<script lang="ts">
	import { ArrowRight, ArrowLeft } from 'phosphor-svelte';
	import { Chart, registerables } from 'chart.js/auto';
	import ChartDataLabels from 'chartjs-plugin-datalabels';
	import Holidays from 'date-holidays';
	import ChartAnnotation, { type EventContext } from 'chartjs-plugin-annotation';
	import type { TaskView, TaskMonthView } from '$lib/api/index.js';
	let { data } = $props();


	Chart.register(...registerables, ChartAnnotation); // Registrera plugins

	type Holiday = {
		date: string;
		start: Date;
		end: Date;
		name: string;
		type: string;
	};

	const today = new Date();
	const MONTHS_IN_YEAR: number = 12;
	let year = $state(today.getFullYear());
	let employmentRate = $state(1); // values from 0.0 to 1.0
	
	let times_list = data.times_list; 
	// Add hours per month
	//let hoursPerMonth = [30, 32, 67, 103, 200, 150, 160, 148, 125, 167, 155, 90];
	let hoursPerMonth: number[] = [];
	times_list.forEach((timeObj) =>
	{
		hoursPerMonth.push(timeObj.totalTimeHours);
	});
	
	let selectedTask = $state() as TaskView //(typeof data.tasks)[number];	
	//let selectedPerson = $state(); // chosen person
	let tasks: typeof data.tasks = $state([]);
	let taskIds = $derived(tasks.map((task) => task.id as string)); // task ids
	let theme = $derived(data.theme.current);

	//let members = $derived(selectedTask.users);

	let canvasVertical = $state() as HTMLCanvasElement; // HTML element
	let canvasHorizontal = $state() as HTMLCanvasElement; // HTML element

	let verticalChart: Chart | null = null; // chart starts with null-value
	let horizontalChart: Chart | null = null; // chart that is shown on desktop

	let linePosX = $state(0); //expected work line x-coordinate
	let linePosY = $state(0); //expected work line y-coordinate
	//let isAdmin = $state(false); // if admin show users as well

	let showLine = $derived(selectedTask == null);

	let months = [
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
	
	
	let hd = new Holidays('SE');
	let redDays: Holiday[] = $state([]); // get red days for a specific year

	$effect(() => {
		let holidays = hd.getHolidays(year);
		redDays = holidays.filter((day) => day.type === 'public'); // get red days for a specific year
	});

	let expectedWork: number = $state(0); // total expected work for a year
	let diffTimeMonths: number[] = $state([]); // "diff-tid" sum of working time of work outside working hours

	// "övertid/mertid" extra work registered by employees
	let extraTimeMonths: number[] = $derived(diffTimeMonths.map((num) => (num < 0 ? 0 : num))); // only store the extra hours worked

	function isNotRedDay(date: Date) {
		// check is a specific day is a red day
		let formattedDate = date.toISOString().split('T')[0];
		return !redDays.some((redDay) => redDay.date.split(' ')[0] === formattedDate);
	}

	$effect(() => {
		// calculates the difference between expected working time and registered hours for a month
		let overTimeTemp = []; // Flex time for each month
		let expectedTimeTemp = 0; // total expected work time for a year
		for (let i = 0; i < MONTHS_IN_YEAR; i++) {
			let currentDate = new Date(year, i, 1); // 1 day of month
			let endDate = new Date(year, i + 1, 0); // last day of month
			let expectedTime = 0; //expected working time for a month
			while (currentDate <= endDate) {
				if (currentDate.getDay() !== 0 && currentDate.getDay() !== 6 && isNotRedDay(currentDate)) {
					// if it is not saturday or sunday
					expectedTime += 8;
				}
				currentDate.setDate(currentDate.getDate() + 1);
			}
			expectedTimeTemp += expectedTime;
			overTimeTemp.push(hoursPerMonth[i] - expectedTime); // calculate flex time
		}
		expectedWork = expectedTimeTemp;
		diffTimeMonths = overTimeTemp;
	});

	// eslint-disable-next-line no-use-before-define
	function getLinePosition(context: EventContext) {
		// updates the variables that keep track of the position of the expected work line
		const { x2, y2 } = context.element;
		linePosX = x2;
		linePosY = y2;
	}

	function drawExtraLine(context: EventContext) {
		// Extends the line that shows expected work outside the diagram
		if (showLine) {
			const ctx = context.chart.ctx;
			const { x, y, options } = context.element;
			ctx.save();
			ctx.lineWidth = typeof options.borderWidth === 'number' ? options.borderWidth : 1;
			ctx.strokeStyle = typeof options.borderColor === 'string' ? options.borderColor : '#000';
			ctx.lineDashOffset =
				typeof options.borderDashOffset === 'number' ? options.borderDashOffset : 0;
			ctx.beginPath();

			ctx.moveTo(x, y); // end point for annotation line
			ctx.lineTo(x, y + 50);
			ctx.stroke();
			ctx.restore();
		}
		return true;
	}
	// Declare all the colors used in the charts
	let color_primary = ""; 
	let color_base = ""; 
	let color_primary_content = "";
	let color_success = "";
	let color_error = "";

	function updateColors() {
		color_primary = getComputedStyle(document.documentElement)
			.getPropertyValue('--color-primary')
			.trim();
		color_base = getComputedStyle(document.documentElement)
			.getPropertyValue('--color-base-400')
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

	function replaceData(chart: Chart | null, newData: number[]) {
    	// Works good to replace data in chart
		if (chart != null) {
			chart.data.datasets.forEach((dataset) => {
				dataset.data = newData;
			});
			chart.update();
		}
	}

	$effect(() => {
		if (verticalChart) {
			// canvas can only hold one chart at a time
			verticalChart.destroy();
		}
		if (theme) { // Update colors when theme changes
			updateColors();
		}

		verticalChart = new Chart(canvasVertical, {
			type: 'bar',
			data: {
				labels: months,
				datasets: [
					{
						label: 'Arbetade timmar',
						data: hoursPerMonth,
						backgroundColor: color_primary,
						borderColor: color_base,
						borderWidth: 1,
						borderRadius: 15
					}
				]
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
						font: {
							family: 'korolev',
							weight: 'bold',
							size: MONTHS_IN_YEAR
						},

						labels: {
							name: {
								anchor: 'end',
								align: 'left',
								offset: 5,
								formatter: function (value) {
									if (value === 0){
										return '';
									}
									return value + ' h';
								}
							},
							value: {
								anchor: 'end',
								align: 'end',
								formatter: function (value, context) {
									let index = context.dataIndex;
									let difference = diffTimeMonths[index];
									if (difference > 0) {
										return '+ ' + difference;
									} else {
										return difference;
									}
								},
								color: function (context) {
									let index = context.dataIndex;
									let time = diffTimeMonths[index];
									if (time >= 0) return color_success;
									else return color_error;
								},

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
								type: 'line',
								xMin: (employmentRate * expectedWork) / MONTHS_IN_YEAR,
								xMax: (employmentRate * expectedWork) / MONTHS_IN_YEAR,
								beforeDraw: drawExtraLine,
								borderColor: getComputedStyle(document.documentElement)
									.getPropertyValue('--color-base-600')
									.trim(),
								borderWidth: 2,
								display: showLine,
								borderDash: [6, 4],
								label: {
									content: 'Förväntad arbetstid',
									display: showLine,
									position: 'start',
									yAdjust: 80, // place label below chart
									color: 'white',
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
	});

	$effect(() => {
		if (horizontalChart) {
			// canvas can only hold one chart at a time
			horizontalChart.destroy();
		}
		if (theme) {
			updateColors();
		}
		horizontalChart = new Chart(canvasHorizontal, {
			type: 'bar',
			data: {
				labels: months,
				datasets: [
					{
						label: 'Arbetade timmar',
						data: hoursPerMonth,
						backgroundColor: color_primary,
						borderColor: color_base,
						borderWidth: 1,
						borderRadius: 15
					}
				]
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
						font: {
							family: 'korolev',
							weight: 'bold',
							size: MONTHS_IN_YEAR
						},
						labels: {
							name: {
								anchor: 'end',
								align: 'start',
								offset: 5,
								color: color_primary_content,
								formatter: function (value) {
									if (value === 0){
										return '';
									}
									return value + ' h';
								}
							},
							value: {
								anchor: 'end',
								align: 'end',
								formatter: function (value, context) {
									let index = context.dataIndex;
									let difference = diffTimeMonths[index];
									if (difference > 0) {
										return '+ ' + difference;
									} else {
										return difference;
									}
								},
								color: function (context) {
									let index = context.dataIndex;
									let time = diffTimeMonths[index];
									if (time >= 0) return color_success;
									else return color_error;
								},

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
							line1: {
								type: 'line',
								borderDash: [6, 4],
								yMin: (employmentRate * expectedWork) / MONTHS_IN_YEAR,
								yMax: (employmentRate * expectedWork) / MONTHS_IN_YEAR,
								borderColor: color_primary_content,
								borderWidth: 2,
								display: showLine
							}
						}
					}
				}
			},
			plugins: [ChartDataLabels, ChartAnnotation]
		});
	});

	// Watch for changes and update the chart
	function nextYear() {
		year = year + 1;
		// TODO: retrieve data for next year
		// update bar chart with next year's data
		let url = `/api/statistics?year=${year}`;
		fetchTimes(url);
	}

	function previousYear() {
		year = year - 1;
		// TODO: retrieve data for previous year
		// update bar chart with previous year's data
	}

	async function fetchTimes(url: string) {
		const response = await fetch(url, {
			method: 'GET'
		});
		times_list = await response.json();		
		hoursPerMonth = []; // Remove old items
		// Add new times
		times_list.forEach((timeObj) =>
		{
			hoursPerMonth.push(timeObj.totalTimeHours);
		});
		replaceData(verticalChart, hoursPerMonth);
		replaceData(horizontalChart, hoursPerMonth);
	}

	
	function taskHasChanged() {
		// When selectedTask is changed, do an API call
		//console.log("hoursPerMonth before API-call:", hoursPerMonth);
		let url = '';
		if (selectedTask != null) {
			// retrieve items for a specific task
			url =`/api/statistics?year=${year}&taskId=${selectedTask.id}`;
			console.log("Retrieving time for ONE task.");
		} else {
			// retrieve items for all tasks
			url = `/api/statistics?year=${year}`;
			console.log("Retrieving time for ALL tasks.");
		}
		fetchTimes(url);
		console.log("after API-call:");
	}

</script>

<svelte:head>
	<title>Min statistik</title>
</svelte:head>
<div class="grid gap-5 pt-10">
	<h1 class="text-4xl font-bold">Min statistik</h1>
	<div class="relative z-31 flex items-center gap-4">
		<!-- Personer -->
		<!-- Not implemented with backend yet
		{#if isAdmin}
			<div class="flex flex-col gap-1">
				<p class="font font-light">Personer</p>
				<select class="select select-primary w-full justify-center" bind:value={selectedPerson}>
					<option disabled selected>Person</option>
					{#each members as person (person.id)}
						<option value={person}>{person.id}</option>
					{/each}
				</select>
			</div>
		{/if}-->
		<!-- Uppgifter -->
		<div class="flex flex-col gap-1">
			<p class="font font-light">Uppgifter</p>
			<select class="select select-primary w-full justify-center" bind:value={selectedTask} onclick={taskHasChanged}>
				<option value={null} selected>Alla uppgifter</option>
				{#each data.tasks.filter((task) => !taskIds.includes(task.id)) as task (task.id)}
					<option value={task}>{task.name}</option>
				{/each}
			</select>
		</div>
		<!-- Sysselsättningsgrad -->
		<div class="flex flex-col gap-1">
			<p class="font font-light">Sysselsättningsgrad</p>
			<select class="select select-primary w-full justify-center" bind:value={employmentRate}>
				<option value={1} selected>100%</option>
				<option value={0.9}>90%</option>
				<option value={0.8}>80%</option>
				<option value={0.75}>75%</option>
				<option value={0.5}>50%</option>
				<option value={0.25}>25%</option>
			</select>
		</div>
	</div>
	<div class="relative z-21 flex items-center gap-2">
		<h1 class="text-2xl">{year}</h1>
		<div class="tooltip tooltip-bottom z-22" data-tip="Föregående år">
			<button class="btn btn-square" onclick={previousYear}>
				<ArrowLeft size="16" />
			</button>
		</div>
		<div class="tooltip tooltip-bottom z-22" data-tip="Nästa år">
			<button class="btn btn-square" onclick={nextYear}>
				<ArrowRight size="16" />
			</button>
		</div>
	</div>

	<!-- Vertical barchart for desktop, horizontal for mobile -->
	<div class="flex w-full flex-col items-center justify-between overflow-visible">
		<div
			class="chart-container relative z-11 flex h-176 w-full items-center justify-center sm:hidden"
		>
			<!-- Desktop -->
			<canvas bind:this={canvasVertical} bind:this={canvasVertical}></canvas>
		</div>
		<div
			class="chart-container content-box relative z-11 flex hidden h-146 w-full items-center justify-center pb-10 sm:block"
		>
			<!-- Mobile -->
			<canvas bind:this={canvasHorizontal} bind:this={canvasHorizontal}></canvas>
			{#if showLine}
				<div
					class="absolute flex justify-center text-nowrap"
					style="top: {linePosY - 10}px; left: {linePosX + 10}px;"
				>
					<h2>Förväntad arbetstid</h2>
				</div>
			{/if}
		</div>

		<!--Summary of work and flex hours-->
		<div class="w-full p-1">
			<div class="p. flex w-full items-center justify-between">
				<h2 class="font font-bold">Antal arbetade timmar:</h2>
				<p>{hoursPerMonth.reduce((sum, current) => sum + current, 0)}</p> <!-- summera timmarna i listan -->
			</div>
			<div class="flex justify-between">
				<h2 class="font font-bold">Difftid:</h2>
				<p>{diffTimeMonths.reduce((sum, current) => sum + current, 0).toFixed(1)}</p>
			</div>
		</div>
	</div>
	{#if selectedTask === null}
		<!-- if all tasks are selected -->
		<div class="border-t pt-10 align-middle text-xl font-bold">
			<h2>Accumulerad diff-, över- och mertid</h2>
		</div>

		<!--Table for showing summary of data for desktop-->
		<div
			class=" rounded-box border-base-content bg-base-600 hidden overflow-hidden border sm:block"
		>
			<table class="table-pin-cols table-pin-rows table">
				<thead class="bg-primary/50">
					<tr class="z-20">
						<th class="bg-primary/50 text-base-content z-10 rounded-tl-lg border-b"></th>
						{#each months as month (month)}
							<th class="bg-primary/50 text-base-content border-b">{month.substring(0, 3)}</th>
						{/each}
						<th class="bg-primary/50 text-base-content rounded-tr-lg border-b">Totalt</th>
					</tr>
				</thead>
				<tbody>
					<tr class="h-12">
						<th class="bg-primary/50 z-10 border-b font-normal">Difftid</th>
						{#each diffTimeMonths as time, i (i)}
							<td class="border-b text-center">{time}</td>
						{/each}
						<td class="bg-primary/10 border-b text-center"
							>{diffTimeMonths.reduce((sum, current) => sum + current, 0)}</td
						>
					</tr>
					{#if employmentRate === 1}
						<tr class="h-12">
							<th class="bg-primary/50 z-10 rounded-bl-lg font-normal">Övertid</th>
							{#each extraTimeMonths as time, i (i)}
								<td class="text-center">{time}</td>
							{/each}
							<td class="bg-primary/10 text-center"
								>{extraTimeMonths.reduce((sum, current) => sum + current, 0)}</td
							>
						</tr>
					{:else}
						<tr class="h-12">
							<th class="bg-primary/50 z-10 font-normal">Mertid</th>
							{#each diffTimeMonths as time, i (i)}
								<td class="text-center">{time}</td>
							{/each}
							<td class="bg-primary/10 rounded-bl-lg text-center"
								>{extraTimeMonths.reduce((sum, current) => sum + current, 0)}</td
							>
						</tr>
					{/if}
				</tbody>
			</table>
		</div>

		<!--Table for showing summary of data for mobile-->
		<div
			class="rounded-box border-base-content bg-base-600 h-[75vh] overflow-x-auto border sm:hidden"
		>
			<table class="table-pin-cols table-pin-rows table">
				<thead>
					<tr class="z-20">
						<th class="bg-primary/50 text-base-content overflow-hidden rounded-tl-lg border-b"></th>
						<th class="bg-primary/50 text-base-content overflow-hidden border-b">Difftid</th>
						{#if employmentRate === 1}
							<th class="bg-primary/50 text-base-content overflow-hidden rounded-tr-lg border-b"
								>Övertid</th
							>
						{:else}
							<th class="bg-primary/50 text-base-content overflow-hidden rounded-tr-lg border-b"
								>Mertid</th
							>
						{/if}
					</tr>
				</thead>
				<tbody>
					{#each months as month, i (month)}
						<tr class="h-12">
							<th>{month}</th>
							<td>{diffTimeMonths[i]}</td>
							<td>{extraTimeMonths[i]}</td>
						</tr>
					{/each}
					<tr class="h-12">
						<th class="bg-primary/10">Totalt</th>
						<td class="bg-primary/10"
							>{diffTimeMonths.reduce((sum, current) => sum + current, 0)}</td
						>
						<td class="bg-primary/10"
							>{extraTimeMonths.reduce((sum, current) => sum + current, 0)}</td
						>
					</tr>
				</tbody>
			</table>
		</div>
	{/if}
</div>
