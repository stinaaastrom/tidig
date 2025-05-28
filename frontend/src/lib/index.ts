import type { Month, schemas } from './api';
import type { Theme } from './state.svelte';
import type { z } from 'zod';

// place files you want to import through the `$lib` alias in this folder.
export const HTTP = {
	OK: 200,
	CREATED: 201,
	ACCEPTED: 202,
	NO_CONTENT: 204,
	MOVED_PERMANENTLY: 301,
	FOUND: 302,
	NOT_MODIFIED: 304,
	TEMPORARY_REDIRECT: 307,
	BAD_REQUEST: 400,
	UNAUTHORIZED: 401,
	FORBIDDEN: 403,
	NOT_FOUND: 404,
	METHOD_NOT_ALLOWED: 405,
	INTERNAL_SERVER_ERROR: 500
} as const;

export const MINUTES = 60;
export const SECONDS = 60;
export const DAYS = {
	SUNDAY: 0,
	MONDAY: 1,
	TUESDAY: 2,
	WEDNESDAY: 3,
	THURSDAY: 4,
	FRIDAY: 5,
	SATURDAY: 6
} as const;

export const JSON_INDENT = 4;

export const TIMEZONE = 'Europe/Stockholm';

export const MONTHS: Month[] = [
	'January',
	'February',
	'March',
	'April',
	'May',
	'June',
	'July',
	'August',
	'September',
	'October',
	'November',
	'December'
];

type Default = {
	pageSize: number;
	sortedBy: z.infer<typeof schemas.TaskSortedBy>;
	filteredBy: z.infer<typeof schemas.TaskFilteredBy>;
	theme: Theme;
};

export const DEFAULT: Default = {
	pageSize: 10,
	sortedBy: 'StartDateDesc',
	filteredBy: 'Active',
	theme: 'default'
};

export const DEFAULT_PAGE_SIZE = 10;
