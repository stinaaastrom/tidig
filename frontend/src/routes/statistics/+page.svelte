<script lang="ts">
	import { ArrowRight, ArrowLeft, Calendar } from 'phosphor-svelte';
	import Chart from 'chart.js/auto';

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

	$effect(() => {
		new Chart(canvas, {
			type: 'bar',
			data: {
				labels: ['Red', 'Blue', 'Yellow', 'Green', 'Purple', 'Orange'],
				datasets: [
					{
						label: '# of Votes',
						data: [12, 19, 3, 5, 2, 3],
						borderWidth: 1
					}
				]
			},
			options: {
				indexAxis: 'y'
			}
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

<div class="relative z-11 flex h-96 w-full items-center justify-center">
	<canvas bind:this={canvas} bind:this={canvas} class="h-full w-full"></canvas>
</div>
