// This file contains reactive classes that are used to manage global state.

import { page } from '$app/state';
import { MediaQuery } from 'svelte/reactivity';
import type { z } from 'zod';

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
class ThemeController {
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
function setQuery(params: QueryParams, pathname?: string): string {
	const searchParams = new URLSearchParams(page.url.search);

	for (const [key, value] of Object.entries(params)) {
		if (value === null || value === undefined) {
			searchParams.delete(key);
		} else {
			searchParams.set(key, String(value));
		}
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
function setParam(key: string, value: QueryValue, pathname?: string): string {
	return setQuery({ [key]: value }, pathname);
}

/**
 * Parse and validate query parameters using a Zod schema
 * @param schema Zod schema defining the expected query parameters and their types
 * @returns Parsed and validated query parameters object
 * @throws Will throw an error if validation fails
 */
function parseParams<T extends z.ZodType>(schema: T, url: URL): z.infer<T> {
	const urlParams = new URLSearchParams(url.search);
	const rawParams: Record<string, string | null> = {};

	// Extract each parameter that exists in the URL
	for (const [key, value] of urlParams.entries()) {
		rawParams[key] = value;
	}

	// Parse and validate with the provided Zod schema
	return schema.parse(rawParams);
}

export { ThemeController, setQuery, setParam, parseParams };
