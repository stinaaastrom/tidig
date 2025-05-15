import { page } from '$app/state';
import {
	INTERNAL_setQuery,
	INTERNAL_setParam,
	INTERNAL_getParam,
	INTERNAL_getNumberParam,
	INTERNAL_getBooleanParam,
	type QueryParams,
	type QueryValue
} from '.';

const getUrl = () => page.url;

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

export const setQuery = (params: QueryParams, pathname?: string) =>
	INTERNAL_setQuery(params, getUrl(), pathname);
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
export const setParam = (key: string, value: QueryValue, pathname?: string) =>
	INTERNAL_setParam(key, value, getUrl(), pathname);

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
	if (fallback === undefined) {
		return INTERNAL_getParam(key, getUrl());
	}
	return INTERNAL_getParam(key, getUrl(), fallback);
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
	if (fallback === undefined) {
		return INTERNAL_getNumberParam(key, getUrl());
	}
	return INTERNAL_getNumberParam(key, getUrl(), fallback);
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
	if (fallback === undefined) {
		return INTERNAL_getBooleanParam(key, getUrl());
	}
	return INTERNAL_getBooleanParam(key, getUrl(), fallback);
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
