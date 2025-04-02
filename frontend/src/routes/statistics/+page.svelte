<script lang="ts">
	import { ArrowRight, ArrowLeft } from 'phosphor-svelte';
	import { Chart, registerables}  from 'chart.js/auto';
	import ChartDataLabels from 'chartjs-plugin-datalabels';
	import ChartAnnotation from 'chartjs-plugin-annotation';
	import type { PageProps } from '../$types';

	Chart.register(...registerables, ChartAnnotation);  // Registrera plugins
	


	let isCalendarOpen = $state(false);
	function toggleCalendar() {
		isCalendarOpen = !isCalendarOpen;
	}

	const today = new Date();
	let year = $state(today.getFullYear());
	let person = $state(); // chosen person
	let employmentRate = $state(0.9); // values from 0.0 to 1.0

	let { data }: PageProps = $props();
	let selectedTask = $state() as (typeof data.tasks)[number];
	let tasks: typeof data.tasks = $state([]);
	let taskIds = $derived(tasks.map((task) => task.id));


	let canvasVertical = $state() as HTMLCanvasElement; // HTML element	
	let canvasHorizontal = $state() as HTMLCanvasElement; // HTML element

	let verticalChart: Chart | null = null; // chart starts with null-value
	let horizontalChart: Chart | null = null; // chart that is shown on desktop

	let linePosX =  $state(0); //expected work line x-coordinate
	let linePosY =  $state(0); //expected work line y-coordinate

	function getLinePosition(context){
		// updates the variables that keep track of the position of the expected work line
		const {x2, y2} = context.element;
		linePosX = x2;
		linePosY=y2;
	}

	function drawExtraLine(context) {
		// Extends the line that shows expected work outside the diagram
		const ctx = context.chart.ctx;
		const {x, y,options} = context.element;
		ctx.save();
		ctx.lineWidth = options.borderWidth;
		ctx.strokeStyle = options.borderColor;
		ctx.lineDashOffset = options.borderDashOffset;
		ctx.beginPath();
		
		ctx.moveTo(x, y); // end point for annotation line
		ctx.lineTo(x , y+50);
		ctx.stroke();
		ctx.restore();
		return true;
		}

		

	$effect(() => {
        if (verticalChart) {
            // canvas can only hold one chart at a time
            verticalChart.destroy();
        }
        verticalChart = new Chart(canvasVertical, {
			type: 'bar',
			data: {
				labels: ['Januari', 'Februari', 'Mars', 'April', 'Maj', 'Juni', 'Juli', 'Augusti', 'September', 'Oktober', 'November', 'December'],
				datasets: [
					{
						label: 'Arbetade timmar',
						data: [12, 19, 11, 34, 30, 27, 40, 45, 35, 26, 17, 23], //TODO: update with real values
						backgroundColor: getComputedStyle(document.documentElement).getPropertyValue('--color-primary').trim(),
						borderColor: getComputedStyle(document.documentElement).getPropertyValue('--color-base-400').trim(), 
                    	borderWidth: 1, 
                    	borderRadius: 15,
					}
				]
			},
			options: {
			maintainAspectRatio: false,
			responsive: true,
            indexAxis: 'y', 
			layout:{
				padding:{
					bottom: 70,
				}
			},
			scales: {
					x: {  
						grid: {
							display: false,  // remove vertical background lines
						},
						beginAtZero:true,

					},
					y:{
						
						grid: {
							display: false, // remove horizontal background lines
						},
						ticks: {
							display: false,  // Hide labels on y-axis
						},
						beginAtZero:true,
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
					size: 12,
					},
				labels:{
					title:{
						color: getComputedStyle(document.documentElement).getPropertyValue('--color-primary-content').trim(),
						font:{
							weight: 'bold',
							family: 'korolev',
						},
						anchor: 'start', 
						align: 'right',  
						clamp:true,
						formatter: (value, context) => {
							// Return month name
							if (context.chart.data.labels === undefined){
								return '';
							} else {
								return context.chart.data.labels[context.dataIndex]; 
							}	
                    	}
					},
					value: {
						anchor: 'end', 
						align: 'left',  
						offset: 5,
                        color: getComputedStyle(document.documentElement).getPropertyValue('--color-primary-content').trim(),
						formatter: function(value){
							return value + " h";
						}
					},
				}
                },
		
				annotation: {
					clip:false,
					annotations: {
						line1: {
						type: 'line',
						xMin: employmentRate*40,
						xMax: employmentRate*40,
						beforeDraw: drawExtraLine,
						borderColor: getComputedStyle(document.documentElement).getPropertyValue('--color-base-600').trim(),
						borderWidth: 2,
						label: {
							content: 'Förväntad arbetstid',
							display: true,
							position: 'start', 
							yAdjust: 80, // place it below chart
							color: 'white',
							font:{
								family: 'korolev',
								weight: 500,
							},
						},
						
						}
						
						}
					}
				
				},
			},
        plugins: [ChartDataLabels, ChartAnnotation]  
		});
	});

	$effect(() => {
        if (horizontalChart) {
            // canvas can only hold one chart at a time
            horizontalChart.destroy();
        }
        horizontalChart = new Chart(canvasHorizontal, {
			type: 'bar',
			data: {
				labels: ['Januari', 'Februari', 'Mars', 'April', 'Maj', 'Juni', 'Juli', 'Augusti', 'September', 'Oktober', 'November', 'December'],
				datasets: [
					{
						label: 'Arbetade timmar',
						data: [12, 19, 11, 34, 30, 27, 40, 45, 35, 26, 17, 40],
						backgroundColor: getComputedStyle(document.documentElement).getPropertyValue('--color-primary').trim(),
						borderColor: getComputedStyle(document.documentElement).getPropertyValue('--color-base-400').trim(), 
                    	borderWidth: 1, 
                    	borderRadius: 15,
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
							display: false,  // remove vertical background lines
						},
						beginAtZero:true,
						ticks:{
							color: 'black',
							font:{
								family: 'korolev',
								weight: 500,
							},
						}

					},
					y:{
						display:false,
						beginAtZero:true,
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
					size: 12,
					},
				labels:{
					value: {
						anchor: 'end', 
						align: 'start',  
						offset: 5,
                        color: getComputedStyle(document.documentElement).getPropertyValue('--color-primary-content').trim(),
						formatter: function(value){
							return value + " h";
						}
					},
				}
                },
		
				annotation: {
					clip:false,
					beforeDraw: getLinePosition,
					annotations: {
						line1: {
						type: 'line',
						yMin: employmentRate*40,
						yMax: employmentRate*40,
						borderColor: getComputedStyle(document.documentElement).getPropertyValue('--color-base-600').trim(),
						borderWidth: 2,
						label: {
							content: 'Förväntad arbetstid',
							display: true,
							position: 'end', 
							xAdjust: 120, 
							color: 'white',
							font:{
								family: 'korolev',
								weight: 500,
							},
						},
						
						}
						
						}
					}
				
				},
			},
        plugins: [ChartDataLabels, ChartAnnotation]  
		});
	});
	
	

    	// Watch for changes and update the chart
	function nextYear() {
		year = year + 1;

		// TODO: retrieve data for next year
		// update bar chart with next year's data
	}

	function previousYear() {
		year = year - 1;

		// TODO: retrieve data for previous year
		// update bar chart with previous year's data
	}
</script>

<head>
    <title class="text-2xl font-bold">Statistik</title>
</head>

<h1 class="text-2xl font-bold">Statistik</h1>
<div class="relative z-31 flex items-center gap-4">

	<!-- Personer -->
	<div class="flex flex-col gap-1">
		<p class="font font-light">Personer</p>
		<select
			class="select select-primary w-full justify-center"
			bind:value={person}
			onchange={() => {
				//tasks.unshift(optionSelect);
				//isDropdownOpen = false;
			}}
		>
			<!-- Placeholders -->
			<option value="person 1">person 1</option>
			<option value="person 2">person 2</option>
			<option value="person 3">person 3</option>
		</select>
	</div>
	<!-- Uppgifter -->
	<div class="flex flex-col gap-1">
		<p class="font font-light">Uppgifter</p>
		<select
			class="select select-primary w-full justify-center"
			bind:value={selectedTask}
			onchange={() => {
				tasks.unshift(selectedTask);
			}}
		>	<option disabled selected>Uppgift</option>
			{#each data.tasks as task (task.id)}
				<option value={task}>{task.name}</option>
			{/each}
			<!-- Placeholders 
			<option value="uppgift 1">uppgift 1</option>
			<option value="uppgift 2">uppgift 2</option>
			<option value="uppgift 3">uppgift 3</option>-->
		</select>
	</div>
	<!-- Arbetssättningsgrad -->
	<div class="flex flex-col gap-1">
		<p class="font font-light">Arbetssättningsgrad</p>
		<select
			class="select select-primary w-full justify-center"
			bind:value={employmentRate}
			onchange={() => {
				//tasks.unshift(optionSelect);
				//isDropdownOpen = false;
                console.log("employment rate: " + employmentRate);
			}}
            
		>
			<!-- Placeholders -->
			<option value="1">100%</option>
			<option value="0.9">90%</option>
			<option value="0.8">80%</option>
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

<!--Barcharts-->
<div class="flex items-center justify-between flex-col w-full overflow-visible">
<div class="chart-container relative z-11 flex w-full items-center justify-center sm:hidden h-176">
	<canvas bind:this={canvasVertical} bind:this={canvasVertical}></canvas>
</div>
<div class="chart-container relative z-11 flex w-full items-center justify-center hidden sm:block h-146 content-box pb-10 ">
	<canvas bind:this={canvasHorizontal} bind:this={canvasHorizontal}></canvas>
	<div class="absolute flex justify-center text-nowrap" style="top: {linePosY -10}px; left: {linePosX + 10}px;">
		<h2>Förväntad arbetstid</h2>
	</div>
</div>


<!--Summary of work and flex hours-->
<div class="w-full p-1">
	<div class="flex items-center justify-between w-full p.">
	<h2 class="font font-bold">Antal arbetade timmar:</h2>
	<h3>280</h3>
	</div>
	<div class="flex justify-between">
	<h2 class="font font-bold">Flextid:</h2>
	<h3>80</h3>
	</div>
</div>
</div>


