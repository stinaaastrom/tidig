// This file contains the functions to manage query parameters in URLs. It is for internal use only and should not be used directly in the application.
// Instead the exports from ./client.ts and .server.ts should be used.

export type QueryValue = string | number | string[] | number[] | boolean | null | undefined;

export type QueryParams = {
	[key: string]: QueryValue;
};

const stringifyValue = (value: QueryValue): string => {
	if (Array.isArray(value)) {
		return value.map((v) => String(v)).join(',');
	}
	return String(value);
};

/** USE CLIENT OR SERVER SPECIFIC VERSION */
export function INTERNAL_setQuery(params: QueryParams, url: URL, pathname?: string): string {
	const searchParams = new URLSearchParams(url.search);

	for (const [key, value] of Object.entries(params)) {
		if (value === null || value === undefined) {
			searchParams.delete(key);
		} else {
			searchParams.set(key, stringifyValue(value));
		}
	}

	const paramString = searchParams.toString();
	if (!paramString) {
		return pathname ?? url.pathname;
	}

	return `${pathname ?? url.pathname}?${searchParams.toString()}`;
}
/** USE CLIENT OR SERVER SPECIFIC VERSION */
export function INTERNAL_setParam(
	key: string,
	value: QueryValue,
	url: URL,
	pathname?: string
): string {
	return INTERNAL_setQuery({ [key]: value }, url, pathname);
}
/** USE CLIENT OR SERVER SPECIFIC VERSION */
export function INTERNAL_getParam(key: string, url: URL): string | null;
export function INTERNAL_getParam(key: string, url: URL, fallback: string): string;
export function INTERNAL_getParam(key: string, url: URL, fallback?: string): string | null {
	const urlParams = new URLSearchParams(url.search);
	return urlParams.get(key) ?? fallback ?? null;
}
/** USE CLIENT OR SERVER SPECIFIC VERSION */
export function INTERNAL_getNumberParam(key: string, url: URL): number | null;
export function INTERNAL_getNumberParam(key: string, url: URL, fallback: number): number;
export function INTERNAL_getNumberParam(key: string, url: URL, fallback?: number): number | null {
	const value = INTERNAL_getParam(key, url);
	if (value === null) return fallback ?? null;

	const parsedValue = Number(value);
	return isNaN(parsedValue) ? (fallback ?? null) : parsedValue;
}
/** USE CLIENT OR SERVER SPECIFIC VERSION */
export function INTERNAL_getBooleanParam(key: string, url: URL): boolean | null;
export function INTERNAL_getBooleanParam(key: string, url: URL, fallback: boolean): boolean;
export function INTERNAL_getBooleanParam(
	key: string,
	url: URL,
	fallback?: boolean
): boolean | null {
	const value = INTERNAL_getParam(key, url);
	if (value === null) return fallback ?? null;

	const lowerValue = value.toLowerCase();
	if (lowerValue === 'true') return true;
	if (lowerValue === 'false') return false;

	return fallback ?? null;
}
