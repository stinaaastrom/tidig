<script lang="ts" generics="T">
	import { type MonthValue } from '$lib/api';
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
	import { MONTHS } from '$lib';
	import type { Snippet } from 'svelte';

	type Row = {
		item: T;
		name: string;
		values: Array<MonthValue>;
	};

	type Props = {
		rows: Row[];
		title?: Snippet<[T]>;
		csvRowName?: (row: Row) => string;
		csvTitle?: string;
		csvFilename?: string;
	};

	let { rows, title, csvRowName, csvTitle, csvFilename }: Props = $props();

	let headers = $derived(getHeaders(MONTHS));
	let totals = $derived(getTotals(rows));
</script>

<div class="max-h-[70dvh] overflow-x-auto overflow-y-scroll">
	<table class="table text-center">
		<thead>
			<tr>
				<th class="sticky top-0 left-0 z-10">
					<CsvDownload {rows} rowName={csvRowName} title={csvTitle} filename={csvFilename} />
				</th>
				{#each headers as header, index (index)}
					<th class={['sticky top-0', index === headers.length - 1 && 'z-10 sm:right-0']}
						>{header}</th
					>
				{/each}
			</tr>
		</thead>
		<tbody>
			{#each rows as row, index (index)}
				<tr class="hover:bg-base-200 group font-mono">
					<th class="group-hover:bg-base-200 font-primary sticky left-0 !min-w-32 text-left">
						{#if title}
							{@render title(row.item)}
						{:else}
							{row.name}
						{/if}
					</th>
					{#each row.values as value, index (index)}
						<td>{format(value.minutes)}</td>
					{/each}

					{#each QUARTERS as quarter, index (index)}
						<td>{format(getQuarter(row, quarter))}</td>
					{/each}
					<th class="group-hover:bg-base-200 sticky sm:right-0">
						{format(totals[index])}
					</th>
				</tr>
			{/each}
		</tbody>
		<tfoot>
			<tr class="font-mono">
				<th class="font-primary sticky bottom-0 left-0 z-10 text-left">
					<div class="pl-2">Total</div>
				</th>
				{#each MONTHS as month, index (index)}
					<td class="sticky bottom-0">
						{format(getMonthTotal(month, rows))}
					</td>
				{/each}
				{#each QUARTERS as quarter, index (index)}
					<td class="sticky bottom-0">{format(getQuarterTotal(quarter, rows))}</td>
				{/each}
				<th class="sticky bottom-0 z-10 sm:right-0">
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
		background-color: var(--color-base-100);
	}
</style>
