import { page } from '$app/state';

export type QueryValue = string | number | string[] | number[] | boolean | null | undefined;

export type QueryParams = {
	[key: string]: QueryValue;
};

const getUrl = () => page.url;
/**
 * Converts a QueryValue to a string representation.
 * If the value is an array, it joins the elements with commas.
 * Otherwise, it converts the value to a string.
 *
 * @param {QueryValue} value - The value to convert.
 * @returns {string} The string representation of the value.
 */
const stringifyValue = (value: QueryValue): string => {
	if (Array.isArray(value)) {
		return value.map((v) => String(v)).join(',');
	}
	return String(value);
};

/**
 * Generates a new URL based on the current page URL, updating query parameters.
 *
 * @param {QueryParams} params - Key-value pairs to set or delete in the query string.
 *                                If a value is `null` or `undefined`, the key is removed.
 * @param {Options} [options] - Optional settings.
 * @param {string} [options.pathname] - If provided, replaces the current pathname.
 * @returns {string} The updated URL string with the modified query parameters.
 *
 * @example
 * // Assuming current url is 'https://example.com/products?category=books'
 * setQuery({ sort: 'price' });
 * // Returns: '/products?category=electronics&sort=price'
 *
 * setQuery({ category: null });
 * // Returns: '/products'
 *
 * setQuery({ search: 'laptop', category: 'computer' }, { pathname: '/search' });
 * // Returns: '/search?search=laptop&category=computer'
 */

export const setQuery = (params: QueryParams, pathname?: string) => {
	const searchParams = new URLSearchParams(page.url.search);

	for (const [key, value] of Object.entries(params)) {
		if (value === null || value === undefined) {
			searchParams.delete(key);
		} else {
			searchParams.set(key, stringifyValue(value));
		}
	}

	const paramString = searchParams.toString();
	if (!paramString) {
		return pathname ?? page.url.pathname;
	}

	return `${pathname ?? page.url.pathname}?${searchParams.toString()}`;
};
/**
 * Sets a single query parameter in the URL.
 *
 * @param {string} key - The name of the query parameter to set.
 * @param {string | number | boolean} value - The value to assign to the query parameter.
 * @param {string} [pathname] - If provided, replaces the current pathname.
 * @returns {string} The updated URL string with the modified query parameter.
 *
 * @example
 * Assuming current url is 'https://example.com/products'
 * setParam('category', 'electronics');
 * // Returns: '/products?category=electronics'
 */
export const setParam = (key: string, value: QueryValue, pathname?: string): string =>
	setQuery({ [key]: value }, pathname);

/**
 * Get the value of a specific query parameter from the URL.
 * First attempts to use the request event's URL, then falls back to the page URL.
 *
 * @param key - The name of the query parameter to retrieve.
 * @param fallback - Optional fallback value to return if parameter is missing.
 * @returns The value of the query parameter, fallback value, or null if no fallback provided.
 *
 * @example
 * // With fallback (always returns string)
 * const category = getParam('category', 'all') // Returns: actual value or 'all'
 *
 * @example
 * // Without fallback (may return null)
 * const category = getParam('category') // Returns: actual value or null
 */
export function getParam(key: string): string | null;
export function getParam(key: string, fallback: string): string;
export function getParam(key: string, fallback?: string): string | null {
	const urlParams = new URLSearchParams(page.url.search);
	return urlParams.get(key) ?? fallback ?? null;
}

/**
 * Extract a number value from a URL query parameter.
 * Returns a fallback value if the parameter doesn't exist or isn't a valid number.
 *
 * @param key - The name of the query parameter to retrieve.
 * @param fallback - Optional fallback value to return if parameter is missing or invalid.
 * @returns The parameter value as a number, fallback value, or null if no fallback provided.
 *
 * @example
 * // With fallback (always returns number)
 * const price = getNumberParam('price', 0) // Returns: actual value or 0
 *
 * @example
 * // Without fallback (may return null)
 * const price = getNumberParam('price') // Returns: actual value or null
 */
export function getNumberParam(key: string): number | null;
export function getNumberParam(key: string, fallback: number): number;
export function getNumberParam(key: string, fallback?: number): number | null {
	const value = getParam(key);
	if (value === null) return fallback ?? null;

	const parsedValue = Number(value);
	return isNaN(parsedValue) ? (fallback ?? null) : parsedValue;
}

/**
 * Extract a boolean value from a URL query parameter.
 * Accepts 'true' or 'false' (case-insensitive) as valid boolean values.
 * Returns a fallback value if the parameter doesn't exist or isn't a valid boolean.
 *
 * @param key - The name of the query parameter to retrieve.
 * @param fallback - Optional fallback value to return if parameter is missing or invalid.
 * @returns The parameter value as a boolean, fallback value, or null if no fallback provided.
 *
 * @example
 * // With fallback (always returns boolean)
 * const isDarkMode = getBooleanParam('darkMode', false) // Returns: actual value or false
 *
 * @example
 * // Without fallback (may return null)
 * const isDarkMode = getBooleanParam('darkMode') // Returns: actual value or null
 */
export function getBooleanParam(key: string): boolean | null;
export function getBooleanParam(key: string, fallback: boolean): boolean;
export function getBooleanParam(key: string, fallback?: boolean): boolean | null {
	const value = getParam(key);
	if (value === null) return fallback ?? null;

	const lowerValue = value.toLowerCase();
	if (lowerValue === 'true') return true;
	if (lowerValue === 'false') return false;

	return fallback ?? null;
}

export function keepParams(keys: string[], pathname: string) {
	const url = getUrl();
	const searchParams = new URLSearchParams(url.search);
	const newSearchParams = new URLSearchParams();

	for (const key of keys) {
		if (searchParams.has(key)) {
			newSearchParams.set(key, searchParams.get(key)!);
		}
	}

	return `${pathname}?${newSearchParams.toString()}`;
}
