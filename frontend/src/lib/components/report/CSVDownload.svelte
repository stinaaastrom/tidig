<script lang="ts" generics="T">
	import type { MonthValue } from '$lib/api';
	import { FileCsv } from 'phosphor-svelte';
	import {
		format,
		getHeaders,
		getQuarter,
		getQuarterTotal,
		getTotals,
		QUARTERS
	} from './utils.svelte';

	type Row = {
		item: T;
		name: string;
		values: Array<MonthValue>;
	};

	type Props = {
		rows: Row[];
		btnClass?: string;
	};

	let { rows, btnClass }: Props = $props();

	let dates = $derived(rows[0].values.map((value) => value.month));
	let headers = $derived(getHeaders(dates));
	let totals = $derived(getTotals(rows));

	const formatCSV = () => {
		const csvRows = rows.map((row, index) => {
			const values = row.values.map((value) => value.minutes);
			const total = totals[index];
			const formattedValues = values.map((value) => format(value));
			const quarterValues = QUARTERS.map((quarter) => format(getQuarter(row, quarter)));
			const totalValue = format(total);
			return [`"${row.name}"`, ...formattedValues, ...quarterValues, totalValue].join(',');
		});

		const footer = [
			...totals.map((total) => format(total)),
			...QUARTERS.map((quarter) => format(getQuarterTotal(quarter, rows))),
			format(totals.reduce((acc, total) => acc + total, 0))
		].join(',');

		return [['Uppgift', ...headers].join(','), ...csvRows, footer].join('\n');
	};

	const download = () => {
		const csvContent = formatCSV();
		const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.setAttribute('href', url);
		a.setAttribute('download', 'report.csv');
		a.click();
		URL.revokeObjectURL(url);
	};
</script>

<button onclick={() => download()} class="btn btn-success btn-wide {btnClass}">
	Ladda ner
	<FileCsv class="size-6" />
</button>
