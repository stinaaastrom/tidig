// This file contains reactive classes that are used to manage global state.

import { getRequestEvent } from '$app/server';
import { page } from '$app/state';
import { MediaQuery } from 'svelte/reactivity';

const themes = ['dark', 'light', 'default'] as const;
type Theme = (typeof themes)[number];

// Help me write a comment for this class, say that the .current property always return the current theme, which is "dark" or "light". It will reactively update when the system theme changes and manually when the user selects a theme
// Dont include about the implementation of the class, just the purpose of the class
// it can be accessed in any page by data.theme

/**
 * ThemeController manages the theme of the application.
 *
 * It provides a way to get the current theme based
 *
 * @param {string} theme - The initial theme to set. It can be 'dark', 'light', or 'default'.
 *
 * @property {Theme} current - The current theme based on the user's selection or system preference.
 *
 * @example
 * if (themeController.current === 'dark') {
 *  // Apply dark theme styles
 * }
 */
export class ThemeController {
	#prefersDark = new MediaQuery('(prefers-color-scheme: dark)');
	#systemTheme = $derived(this.#prefersDark.current ? themes[0] : themes[1]);

	// Bind the selected theme to this for reactive updates
	selectedTheme = $state() as Theme;
	current = $derived.by(() => {
		if (this.selectedTheme === 'default') {
			return this.#systemTheme;
		}
		return this.selectedTheme;
	});

	constructor(theme: string) {
		if (themes.includes(theme as Theme)) {
			this.selectedTheme = theme as Theme;
		} else {
			this.selectedTheme = 'default';
		}
	}
}

type QueryValue = string | number | boolean | null | undefined;

type QueryParams = {
	[key: string]: QueryValue;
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
export function setQuery(params: QueryParams, pathname?: string): string {
	const searchParams = new URLSearchParams(page.url.search);

	for (const [key, value] of Object.entries(params)) {
		if (value === null || value === undefined) {
			searchParams.delete(key);
		} else {
			searchParams.set(key, String(value));
		}
	}

	const paramString = searchParams.toString();
	if (!paramString) {
		return pathname ?? page.url.pathname;
	}

	return `${pathname ?? page.url.pathname}?${searchParams.toString()}`;
}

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
export function setParam(key: string, value: QueryValue, pathname?: string): string {
	return setQuery({ [key]: value }, pathname);
}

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
	try {
		const req = getRequestEvent();
		return req.url.searchParams.get(key) ?? fallback ?? null;
	} catch {
		const urlParams = new URLSearchParams(page.url.search);
		return urlParams.get(key) ?? fallback ?? null;
	}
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
