<script lang="ts" generics="T">
	import CsvDownload from './CSVDownload.svelte';
	import { ReportData, type Row } from './data.svelte';
	import type { Snippet } from 'svelte';

	type Props = {
		rows: Row<T>[];
		formatRowName?: Snippet<[T]>;
		rowName?: (row: Row<T>) => string;
		csvTitle?: string;
		csvFilename?: string;
	};

	let { rows, formatRowName, rowName, csvTitle: csvTitle, csvFilename }: Props = $props();

	const reportData = $derived(new ReportData({ rows, title: csvTitle, rowName }));
</script>

<div class="max-h-[70dvh] overflow-x-auto overflow-y-scroll">
	<table class="table text-center">
		<thead>
			<tr>
				<th class="sticky top-0 z-10 sm:left-0">
					<CsvDownload {rows} {rowName} title={csvTitle} filename={csvFilename} />
				</th>
				{#each reportData.header.slice(1) as header, index (index)}
					<th class={['sticky top-0', index === reportData.header.length && 'z-10 sm:right-0']}
						>{header}</th
					>
				{/each}
			</tr>
		</thead>
		<tbody>
			{#each reportData.rows as row, index (index)}
				<tr class="hover:bg-base-200 group font-mono">
					<th class="group-hover:bg-base-200 font-primary sticky left-0 !min-w-32 text-left">
						{#if formatRowName}
							{@render formatRowName(row.item)}
						{:else}
							{name}
						{/if}
					</th>
					{#each row.values as value, index (index)}
						<td
							class={[
								index === row.values.length - 1 && 'group-hover:bg-base-200 sticky sm:right-0'
							]}>{value}</td
						>
					{/each}
				</tr>
			{/each}
		</tbody>
		<tfoot>
			<tr class="font-mono">
				<th class="font-primary sticky bottom-0 left-0 z-10 text-left">
					<div class="pl-2">{reportData.footer.name}</div>
				</th>
				{#each reportData.footer.values as value, index (index)}
					<td
						class={[
							'sticky bottom-0',
							index === reportData.footer.values.length - 1 && 'z-10 sm:right-0'
						]}
					>
						{value}
					</td>
				{/each}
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
