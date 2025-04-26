// This file contains reactive classes that are used to manage global state.

import { MediaQuery } from 'svelte/reactivity';

const themes = ['dark', 'light', 'default'] as const;
type Theme = (typeof themes)[number];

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

export { ThemeController };
