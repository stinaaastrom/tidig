<script lang="ts">
	let currentDate = new Date();
	let daysInMonth = new Date(currentDate.getFullYear(), currentDate.getMonth() + 1, 0).getDate();
	let dates = Array.from({ length: daysInMonth }, (_, i) => {
		let d = new Date(currentDate.getFullYear(), currentDate.getMonth(), i + 1);
		return {
			day: d.toLocaleString('sv-SE', { weekday: 'short' }),
			date: d.getDate(),
			isWeekend: d.getDay() === 0 || d.getDay() === 6
		};
	});

	let activities = ['Programming', 'Meetings', 'Break', 'Exercise'];

	let timeEntries: Record<string, string> = {};
</script>

<div class="overflow-x-auto">
	<div class="min-w-max">
		<div class="bg-base-200 top-0 flex rounded shadow-md">
			<div class="w-24 p-2 text-center font-bold">Datum</div>
			{#each activities as activity}
				<div class="w-32 border-l p-2 text-center font-bold">{activity}</div>
			{/each}
		</div>

		<div class="max-h overflow-y-auto">
			{#each dates as { day, date, isWeekend }}
				<div class="bg-base-100 flex border-b {isWeekend ? 'text-red-500' : ''}">
					<div class="w-24 p-2 text-center">
						<div class="font-medium">{day}</div>
						<div>{date}</div>
					</div>

					{#each activities as activity}
						<div class="w-32 border-l p-4">
							<input
								type="text"
								bind:value={timeEntries[`${date}-${activity}`]}
								class="focus:ring-primary w-full rounded border px-2 py-1 text-center focus:ring"
								placeholder="0h 0m"
							/>
						</div>
					{/each}
				</div>
			{/each}
		</div>
	</div>
</div>
