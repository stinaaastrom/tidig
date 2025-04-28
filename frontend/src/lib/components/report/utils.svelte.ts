import { MINUTES, SECONDS } from '$lib';
import { schemas, type MonthValue, type Month } from '$lib/api';

type Quarter = (typeof QUARTERS)[number];
type Row<T> = {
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


export const getTotals = <T>(rows: Row<T>[]) => rows.map((row) => row.values.reduce((acc, value) => acc + value.minutes, 0));

export const getDates = <T>(rows: Row<T>[]) => rows[0].values.map((value) => value.month);

export const getHeaders = (dates: Month[]) => {
    const monthHeaders = dates.map((date) => date.slice(0, MONTH_LENGTH));
    return [...monthHeaders, ...QUARTERS, 'Total'];
};

export const getQuarter = <T>(row: Row<T>, quarter: Quarter) =>
    row.values.reduce((acc, value) => {
        if (QUARTER_MONTHS[quarter].includes(value.month)) {
            return acc + value.minutes;
        }
        return acc;
    }, 0);

export const getMonthTotal = <T>(month: Month, rows: Row<T>[]) =>
    rows.reduce((acc, row) => {
        const monthValue = row.values.find((value) => value.month === month);
        return acc + (monthValue ? monthValue.minutes : 0);
    }, 0);

export const getQuarterTotal = <T>(quarter: Quarter, rows: Row<T>[]) =>
    rows.reduce((acc, row) => acc + getQuarter(row, quarter), 0);

export const format = (minutes: number) => {
    const hours = Math.floor(minutes / SECONDS);
    const remainingMinutes = minutes % MINUTES;
    return `${String(hours).padStart(FORMAT_PADDING, '0')}h ${String(remainingMinutes).padStart(FORMAT_PADDING, '0')}m`;
};

