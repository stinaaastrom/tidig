<script lang="ts">
	import { ArrowRight, ArrowLeft, Calendar } from 'phosphor-svelte';
	import { Chart, registerables}  from 'chart.js/auto';
	import ChartDataLabels from 'chartjs-plugin-datalabels';
	import ChartAnnotation from 'chartjs-plugin-annotation';

	Chart.register(...registerables, ChartAnnotation);  // Registrera plugins
	


	let isCalendarOpen = $state(false);
	function toggleCalendar() {
		isCalendarOpen = !isCalendarOpen;
	}

	const today = new Date();
	let year = $state(today.getFullYear());
	let task = $state();
	let person = $state();
	let employmentRate = $state();

	let canvas = $state() as HTMLCanvasElement;
	
	function drawExtraLine(context) {
		const ctx = context.chart.ctx;
		const width = context.chart.canvas.width;
		const {x, y, x2, y2, options} = context.element;
		ctx.save();
		ctx.lineWidth = options.borderWidth;
		ctx.strokeStyle = options.borderColor;
		ctx.lineDashOffset = options.borderDashOffset;
		ctx.beginPath();

		ctx.moveTo(x, y);
		ctx.lineTo(x , y+50);
		ctx.stroke();
		ctx.restore();
		return true;
		}
	
	$effect(() => {
		new Chart(canvas, {
			type: 'bar',
			data: {
				labels: ['Januari', 'Februari', 'Mars', 'April', 'Maj', 'Juni', 'Juli', 'Augusti', 'September', 'Oktober', 'November', 'December'],
				datasets: [
					{
						label: 'Arbetade timmar',
						data: [12, 19,11, 34, 30, 27,40, 45, 35, 26, 17, 23],
						backgroundColor: getComputedStyle(document.documentElement).getPropertyValue('--color-primary').trim(),
						borderColor: getComputedStyle(document.documentElement).getPropertyValue('--color-base-400').trim(), 
                    	borderWidth: 1, 
                    	borderRadius: 8,
					}
				]
			},
			options: {
			aspectRatio:0.95,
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
						
						color: 'black',
						font:{
							weight: 'bold',
							family: 'korolev',
						},
						anchor: 'start', 
						align: 'right',  
						clamp:true,
						formatter: (value, context) => {
							// Return month name to a corresponding value or empty string if the value does not have a matching month
							if (context.chart.data.labels === undefined){
								return '';
							}else{
								return context.chart.data.labels[context.dataIndex]; 
							}
							
                    	}
					},
					value: {
						anchor: 'end', 
						align: 'right',  
						offset: 5,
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
						xMin: 12,
						xMax: 12,
						beforeDraw: drawExtraLine,
						borderColor: getComputedStyle(document.documentElement).getPropertyValue('--color-base-600').trim(),
						borderWidth: 2,
						label: {
							content: 'Förväntad arbetstid',
							display: true,
							position: 'start', 
							yAdjust: 80, 
							//backgroundColor:'transparent',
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

<h1 class="text-2xl font-bold">Statistik</h1>
<div class="relative z-31 flex items-center gap-4">
	<!-- Personer -->
	<div class="flex flex-col gap-1">
		<p class="font font-light">Personer</p>
		<select
			class="select select-primary w-30 justify-center"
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
			class="select select-primary w-30 justify-center"
			bind:value={task}
			onchange={() => {
				//tasks.unshift(optionSelect);
				//isDropdownOpen = false;
			}}
		>
			<!-- Placeholders -->
			<option value="uppgift 1">uppgift 1</option>
			<option value="uppgift 2">uppgift 2</option>
			<option value="uppgift 3">uppgift 3</option>
		</select>
	</div>

	<!-- Arbetssättningsgrad -->
	<div class="flex flex-col gap-1">
		<p class="font font-light">Arbetssättningsgrad</p>
		<select
			class="select select-primary w-30 justify-center"
			bind:value={employmentRate}
			onchange={() => {
				//tasks.unshift(optionSelect);
				//isDropdownOpen = false;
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

<div class="flex items-center justify-between flex-col w-full">
<div class="chart-container relative z-11 flex w-full items-center justify-center">
	<canvas bind:this={canvas} bind:this={canvas}></canvas>
</div>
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


