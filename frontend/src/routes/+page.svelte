<script lang="ts">
	import { superForm } from 'sveltekit-superforms';

	let { data } = $props();

	const { form, enhance, errors } = superForm(data.form, {
		dataType: 'json'
	});

	// Swedish short form of weekdays, Mån, Tis, Ons, Tor, Fre, Lör, Sön
	const getDayText = (date: string) => {
		const d = new Date(date);
		const formatter = new Intl.DateTimeFormat('sv-SE', { weekday: 'short' });
		const parts = formatter.formatToParts(d);
		const day = parts.find((part) => part.type === 'weekday')?.value;
		return day?.slice(0, 3).toUpperCase();
	};

	const getDayNumber = (date: string) => {
		return date.split('-')[2];
	};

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
	const formatTime = (time: string): string => {
		if (/^\d{1,2}:\d{2}$/.test(time)) {
			// Matches HH:MM or H:MM
			const [hours, minutes] = time.split(':');
			return `${hours.padStart(2, '0')}:${minutes}`;
		} else if (/^\d{1,2}$/.test(time)) {
			// Matches H or HH
			return `${time.padStart(2, '0')}:00`;
		} else if (/^\d{1,2}\.\d$/.test(time)) {
			// Matches H.M (decimal format)
			const [hours, fraction] = time.split('.');
			const minutes = Math.round(parseFloat(`0.${fraction}`) * 60)
				.toString()
				.padStart(2, '0');
			return `${hours.padStart(2, '0')}:${minutes}`;
		} else if (time === '0') {
			return '00:00';
		}
		return '';
	};

	const formatFormTime = (taskIndex: number, timeIndex: number) => {
		const time = $form.tasks[taskIndex].times[timeIndex].time;
		const formattedTime = formatTime(time);
		if (formattedTime) {
			$form.tasks[taskIndex].times[timeIndex].time = formattedTime;
		}
	};

	const getWeekend = (date: string) => {
		const d = new Date(date);
		const day = d.getDay();
		return day === 0 || day === 6; // Sunday or Saturday
	};
</script>

<!-- Header -->
<h1 class="text-2xl">April 2025</h1>

<!-- Form -->
<form method="POST" use:enhance>
	<div class="rounded-box border-base-content/5 bg-base-100 max-h-[75vh] overflow-x-auto border">
		<table class="table-pin-rows table-pin-cols table">
			<!-- Form header -->
			<thead>
				<tr>
					<th class="z-10 py-2">
						<div class="sm:w-40"></div>
					</th>
					{#each $form.tasks[0]?.times as time (time.id)}
						<td class="px-3 py-2">
							<div
								class="flex flex-col items-center text-center font-normal"
								class:text-error={getWeekend(time.date)}
							>
								<div>{getDayText(time.date)}</div>
								<div class="text-base-content">{getDayNumber(time.date)}</div>
							</div>
						</td>
					{/each}
				</tr>
			</thead>

			<!-- Form body -->
			<tbody>
				<!-- row 1 -->
				{#each $form.tasks as task, taskIndex (task.id)}
					<tr class="hover:bg-base-200">
						<th class="z-10 py-2" title={task.name}>
							{task.name.slice(0, 25)}{task.name.length > 25 ? '...' : ''}
						</th>
						{#each task.times as time, timeIndex (time.id)}
							<td class="p-0">
								<div class="relative">
									<input
										type="text"
										name="time"
										class="peer w-full rounded-none text-center"
										autocomplete="off"
										autocapitalize="none"
										autocorrect="off"
										bind:value={$form.tasks[taskIndex].times[timeIndex].time}
										onblur={() => formatFormTime(taskIndex, timeIndex)}
										onkeydown={(e) => {
											if (e.key === 'Enter') {
												formatFormTime(taskIndex, timeIndex);
											}
										}}
									/>

									<div
										class="bg-base-100 rounded-box absolute top-6 left-1/2 z-10 hidden w-24 -translate-x-1/2 p-2 text-center shadow-md peer-focus:block"
									>
										{formatTime($form.tasks[taskIndex].times[timeIndex].time) || 'Okänt format'}
									</div>

									{#if $errors.tasks?.[taskIndex]?.times?.[timeIndex]?.time}
										<div class="text-error absolute top-4 left-1/2 -translate-x-1/2">Error</div>
									{/if}
								</div>
							</td>
						{/each}
					</tr>
				{/each}
			</tbody>
		</table>
	</div>
	<button type="submit" class="btn btn-primary mt-4 w-full">Spara</button>
</form>

<style>
	th:not(:last-child),
	td:not(:last-child) {
		border-right: var(--border) solid color-mix(in oklch, var(--color-base-content) 5%, #0000);
	}
</style>
