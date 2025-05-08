import type { Month } from './api';

// place files you want to import through the `$lib` alias in this folder.
const HTTP = {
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

const MINUTES = 60;
const SECONDS = 60;
const DAYS = {
	SUNDAY: 0,
	MONDAY: 1,
	TUESDAY: 2,
	WEDNESDAY: 3,
	THURSDAY: 4,
	FRIDAY: 5,
	SATURDAY: 6
} as const;

const JSON_INDENT = 4;

const TIMEZONE = 'Europe/Stockholm';

const MONTHS: Month[] = [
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

export { HTTP, MINUTES, DAYS, JSON_INDENT, SECONDS, TIMEZONE, MONTHS };
