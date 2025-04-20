import type { CalendarDate } from '@internationalized/date';
import type { TaskMonthView } from './api';

type CSVRow = {
	task: string;
	times: {
		date: string;
		minutes: string;
	}[];
};

const getDates = (tasks: TaskMonthView[]) => tasks[0].times.map((time) => time.date.split('T')[0]);

const formatTimeEncode = (time: string) => {
	if (time === '') return '00:00';
	return time;
};

const formatTimeDecode = (time: string): string => {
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

const generate = (tasks: TaskMonthView[]) => {
	const header = ['Uppgift', ...getDates(tasks)].join(',') + '\n';
	const body = tasks
		.map((task) => {
			const row = task.times.map((time) => formatTimeEncode(time.minutes));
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
			task.times.push({ date: header[j], minutes: formatTimeDecode(row[j]) });
		}
		rows.push(task);
	}
	return rows;
};

export { generate, download, parse, type CSVRow };
