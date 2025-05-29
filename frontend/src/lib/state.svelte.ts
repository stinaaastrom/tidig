// This file contains reactive classes that are used to manage global state.
import { MediaQuery } from 'svelte/reactivity';

const themes = ['dark', 'light', 'default'] as const;
export type Theme = (typeof themes)[number];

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

	/**
	 * @description The selected theme, which can be 'dark', 'light', or 'default'.
	 */
	selectedTheme = $state() as Theme;
	/**
	 * @description The current theme, which is either the selected theme or the system theme.
	 * It will reactively update when the system theme changes and manually when the user selects a theme.
	 */
	current = $derived(this.selectedTheme === 'default' ? this.#systemTheme : this.selectedTheme);

	constructor(theme: string) {
		if (themes.includes(theme as Theme)) {
			this.selectedTheme = theme as Theme;
		} else {
			this.selectedTheme = 'default';
		}
	}
}
