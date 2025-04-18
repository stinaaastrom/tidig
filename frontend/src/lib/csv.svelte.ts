import type { CalendarDate } from '@internationalized/date';
import type { TaskMonthView } from './api';

type CSVRow = {
	task: string;
	times: {
		date: string;
		minutes: number;
	}[];
};

const getDates = (tasks: TaskMonthView[]) => tasks[0].times.map((time) => time.date.split('T')[0]);

const formatTime = (time: string) => {
	if (time === '') return '00:00';
	return time;
};

const generate = (tasks: TaskMonthView[]) => {
	const header = ['Uppgift', ...getDates(tasks)].join(',') + '\n';
	const body = tasks
		.map((task) => {
			const row = task.times.map((time) => formatTime(time.minutes));
			return [task.name, ...row].join(',');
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
	a.setAttribute('download', `Tidsredovisning_${date}.csv`);
	a.click();
	URL.revokeObjectURL(url);
};

const parse = (csv: string): CSVRow[] => {
	const lines = csv.split('\n');
	const header = lines[0].split(',');
	const rows: CSVRow[] = [];

	for (let i = 1; i < lines.length; i++) {
		const row = lines[i].split(',');
		if (row.length !== header.length) continue;
		const task: CSVRow = { task: row[0], times: [] };
		for (let j = 1; j < row.length; j++) {
			task.times.push({ date: header[j], minutes: parseInt(row[j]) });
		}
		rows.push(task);
	}
	return rows;
};

export { generate, download, parse };
