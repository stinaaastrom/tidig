<script lang="ts" generics="T">
	import { FileCsv } from 'phosphor-svelte';
	import { ReportData, type Row } from './data.svelte';

	type Props = {
		rows: Row<T>[];
		btnClass?: string;
		rowName?: (row: Row<T>) => string;
		title?: string;
		filename?: string;
	};

	let {
		rows,
		btnClass,
		rowName = (row: Row<T>) => row.name,
		title = 'Namn',
		filename = 'Report'
	}: Props = $props();

	const tableData = $derived(new ReportData({ rows, title, rowName }));

	const download = () => {
		const blob = new Blob([tableData.toCSV()], { type: 'text/csv;charset=utf-8;' });
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.setAttribute('href', url);
		a.setAttribute('download', `${filename}.csv`);
		a.click();
		URL.revokeObjectURL(url);
	};
</script>

<button onclick={() => download()} class="btn btn-success btn-wide {btnClass}">
	Ladda ner
	<FileCsv class="size-6" />
</button>
