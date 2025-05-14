import { MINUTES, MONTHS, SECONDS } from '$lib';
import { schemas, type MonthValue, type Month } from '$lib/api';

export type Quarter = (typeof QUARTERS)[number];
export type Row<T> = {
	item: T;
	name: string;
	values: Array<MonthValue>;
};

const MONTH_LENGTH = 3;
const FORMAT_PADDING = 2;

const M = schemas.Month.Values;
export const QUARTERS = ['Q1', 'Q2', 'Q3', 'Q4'] as const;
const QUARTER_MONTHS: Record<Quarter, Month[]> = {
	Q1: [M.January, M.February, M.March],
	Q2: [M.April, M.May, M.June],
	Q3: [M.July, M.August, M.September],
	Q4: [M.October, M.November, M.December]
};

export const format = (minutes: number) => {
	const hours = Math.floor(minutes / SECONDS);
	const remainingMinutes = minutes % MINUTES;
	return `${String(hours).padStart(FORMAT_PADDING, '0')}:${String(remainingMinutes).padStart(FORMAT_PADDING, '0')}`;
};

type TableDataProps<T> = {
	rows: Row<T>[];
	rowName?: (row: Row<T>) => string;
	title?: string;
};

/**
 * TableData class to handle the data for a table.
 * It provides methods to format the data, calculate totals, and generate CSV output.
 * 
 * Used for creating reports and their corresponding CSV files.
 * 
 * @template T - The type of the item in the row.
 * @property {Row<T>[]} rows - The rows of the table.
 * @property {function} rowName - A function to get the name of a row, used as the first column in the table for each row.
 * @property {string} title - The title of the table, used as the first column in the header.
 */
export class TableData<T> {
	#rows = $state() as Row<T>[];
	#rowName = (row: Row<T>) => row.name;
	#title = $state('Objekt') as string;

	get #dates() {
		return MONTHS
	}

	/**
	 * Get the header of the table.
	 */
	get header() {
		const monthHeaders = this.#dates.map((date) => date.slice(0, MONTH_LENGTH));
		const quarterHeaders = QUARTERS.map((quarter) => quarter);
		return [this.#title, ...monthHeaders, ...quarterHeaders, 'Total'];
	}

	/**
	 * Get the raw data of the table.
	 * With the raw minutes as values
	 */
	rowsRaw() {
		return this.#rows.map((row) => {
			const total = row.values.reduce((acc, value) => acc + value.minutes, 0);
			const quarterTotals = QUARTERS.map((quarter) => this.#getQuarter(row, quarter));
			return {
				name: this.#rowName(row),
				values: [...row.values.map((value) => value.minutes), ...quarterTotals, total],
				item: row.item,
			};
		});
	}
	
	/**
	 * Get the footer of the table.
	 * With the raw minutes as values
	 */
	footerRaw() {
		const monthTotals = MONTHS.map((month) => this.#getMonthTotal(month));
		const querterTotals = QUARTERS.map((quarter) => this.#getQuarterTotal(quarter));
		const totalSum = [...monthTotals, ...querterTotals].reduce((acc, total) => acc + total, 0);
		return {
			name: 'Total',
			values: [...monthTotals, ...querterTotals, totalSum]
		};
	}

	/**
	 * Get the rows of the table.
	 * With the formatted minutes as values
	 */
	get rows() {
		return this.rowsRaw().map((row) => ({
			name: row.name,
			values: row.values.map((value) => format(value)),
			item: row.item,
		}));
	}

	/**
	 * Get the footer of the table.
	 * With the formatted minutes as values
	 */
	get footer() {
		const footerRaw = this.footerRaw();
		return {
			name: footerRaw.name,
			values: footerRaw.values.map((value) => format(value)),
		};
	}

	#getQuarter = (row: Row<T>, quarter: Quarter) =>
		row.values.reduce((acc, value) => {
			if (QUARTER_MONTHS[quarter].includes(value.month)) {
				return acc + value.minutes;
			}
			return acc;
	}, 0);

	#getMonthTotal = (month: Month) =>
		this.#rows.reduce((acc, row) => {
			const monthValue = row.values.find((value) => value.month === month);
			return acc + (monthValue ? monthValue.minutes : 0);
		}, 0);

	#getQuarterTotal = (quarter: Quarter) => this.#rows.reduce((acc, row) => acc + this.#getQuarter(row, quarter), 0);


	/**
	 * Get the CSV representation of the table.
	 * The first row is the header, the last row is the footer.
	 * Each row is separated by a new line.
	 */
	toCSV() {
		const header = this.header.join(',');
		const csvRows = this.rows.map((row) => `${row.name},${row.values.join(',')}`);
		const footer = `${this.footer.name},${this.footer.values.join(',')}`;

		return `${header}\n${csvRows.join('\n')}\n${footer}`;
	}

	constructor({ rows, rowName, title }: TableDataProps<T>) {
		this.#rows = rows;
		if (rowName) this.#rowName = rowName;
		if (title) this.#title = title;
	}
}
