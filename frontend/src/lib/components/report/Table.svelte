<script lang="ts" generics="T">
	import { type MonthValue } from '$lib/api';
	import { FileCsv } from 'phosphor-svelte';
	import {
		format,
		getHeaders,
		getMonthTotal,
		getQuarter,
		getQuarterTotal,
		getTotals,
		QUARTERS
	} from './utils.svelte';
	import CsvDownload from './CSVDownload.svelte';

	type Row = {
		item: T;
		name: string;
		values: Array<MonthValue>;
	};

	type Props = {
		rows: Row[];
	};

	let { rows }: Props = $props();

	let dates = $derived(rows[0].values.map((value) => value.month));
	let headers = $derived(getHeaders(dates));
	let totals = $derived(getTotals(rows));
</script>

<div class="overflow-x-auto">
	<table class="table-pin-rows table-pin-cols table text-center">
		<thead>
			<tr>
				<th class="z-10">
					<!-- <button class="btn btn-success btn-wide">
						Ladda ner
						<FileCsv class="size-6" />
					</button> -->
					<CsvDownload {rows} />
				</th>
				{#each headers as header, index (index)}
					<th>{header}</th>
				{/each}
			</tr>
		</thead>
		<tbody>
			{#each rows as row, index (index)}
				<tr class="hover:bg-base-200 group font-mono">
					<th class="group-hover:bg-base-200 font-primary !min-w-32 text-left">{row.name}</th>
					{#each row.values as value, index (index)}
						<td>{format(value.minutes)}</td>
					{/each}

					{#each QUARTERS as quarter, index (index)}
						<td>{format(getQuarter(row, quarter))}</td>
					{/each}
					<th class="group-hover:bg-base-200">
						{format(totals[index])}
					</th>
				</tr>
			{/each}
		</tbody>
		<tfoot>
			<tr class="font-mono">
				<th class="font-primary text-left">Total</th>
				{#each rows[0].values as value, index (index)}
					<td>
						{format(getMonthTotal(value.month, rows))}
					</td>
				{/each}
				{#each QUARTERS as quarter, index (index)}
					<td>{format(getQuarterTotal(quarter, rows))}</td>
				{/each}
				<th>
					{format(totals.reduce((acc, total) => acc + total, 0))}
				</th>
			</tr>
		</tfoot>
	</table>
</div>

<style>
	td,
	th {
		min-width: 4rem;
		padding-left: 0rem;
		padding-right: 0rem;
	}
</style>
