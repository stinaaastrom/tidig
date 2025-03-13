<script lang="ts">
	let today = new Date();
	let dates: Date[] = $state([]);
	import { Star } from 'phosphor-svelte';

	const getDaysInMonth = (year: number, month: number): number => {
		return new Date(year, month + 1, 0).getDate();
	};
	for (let i = 1; i <= getDaysInMonth(today.getFullYear(), today.getMonth()); i++) {
		dates.push(new Date(today.getFullYear(), today.getMonth(), i));
	}

	let tasks = $state([
		'Programming',
		'Design',
		'Testing',
		'Deployment',
		'Documentation',
		'Maintenance'
	]);

	// loop over 4 times
	for (let i = 0; i < 4; i++) {
		tasks.push(tasks[i] + '_' + (i + 1));
	}

	const getWeekdayShort = (date: Date): string => {
		return date.toLocaleDateString('sv-SE', { weekday: 'short' });
	}

	const formatDate = (date: Date): string => {
		return date.toLocaleDateString("sv-SE", {day:"2-digit", month: "short"});
	}

	function isRedDay(date: Date): boolean {
		// we need to add checks for other red days later
		const day = date.getDay(); // 0 = sunday, 6 = saturday
		return day === 0 || day === 6;
}

	</script>
<form method="POST">
	<div class="h-[75vh] overflow-x-auto">
		<table class="table-zebra table-pin-cols table-pin-rows table">
			<thead>
				<tr class="z-20">
					<th></th>
					{#each tasks as task (task)}
						<th class="text-center">
							<div class="flex gap-2 items-center">
								{task}
								<div class="rating">
									<input type="checkbox" name={"rating-"+task} class="mask mask-star-2 checked:bg-primary" aria-label="1 star"/>
								</div>
							</div>
						</th>
					{/each}
				</tr>
			</thead>
			<tbody>
				{#each dates as date (date)}
					<tr class="h-12">
						<th class="z-10 capitalize px-0 whitespace-nowrap text-center {isRedDay(date) ? 'text-red-700' : ''}">
							<h3>{getWeekdayShort(date)}</h3>
							<h4 class="font-medium">{formatDate(date)}</h4>
						</th>
						{#each tasks as task (task)}
							<td class="text-center">
								<input
									name="{task}-{date}"
									type="text"
									class="input w-16 border-0 px-0 text-center"
									value="00:00"
								/>
							</td>
						{/each}
					</tr>
				{/each}
			</tbody>
		</table>
	</div>
	<button type="submit" class="btn btn-primary mt-4 w-full">Skicka</button>
</form>
