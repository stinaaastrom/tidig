<script lang="ts">
	import type { TaskMonthView } from '$lib/api';
	import type { CalendarDate } from '@internationalized/date';

	type Props = {
		tasks: TaskMonthView[];
		currentDate: CalendarDate;
	};

	let { tasks, currentDate }: Props = $props();

	const getDates = (tasks: TaskMonthView[]) =>
		tasks[0].times.map((time) => time.date.split('T')[0]);

	const formatTimeEncode = (time: string) => {
		if (time === '') return '00:00';
		return time;
	};

	const generate = (tasks: TaskMonthView[]) => {
		const header = `${['Uppgift', ...getDates(tasks), 'Id'].join(',')}\n`;
		const body = tasks
			.map((task) => {
				const row = task.times.map((time) => formatTimeEncode(time.minutes));
				return [task.name, ...row, task.id].join(',');
			})
			.join('\n');
		return header + body;
	};

	const download = (tasks: TaskMonthView[], date: CalendarDate) => {
		const csvContent = generate(tasks);
		const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.setAttribute('href', url);
		a.setAttribute('download', `Tidsredovisning_${date.year}-${date.month}.csv`);
		a.click();
		URL.revokeObjectURL(url);
	};
</script>

<button
	onclick={() => download(tasks, currentDate)}
	type="button"
	class="btn btn-primary btn-outline btn-sm sm:btn-md">CSV Export</button
>
