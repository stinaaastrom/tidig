import { ThemeController } from '$lib/state.svelte';
import type { Transport } from '@sveltejs/kit';

export const transport: Transport = {
	ThemeController: {
		encode: (value) => value instanceof ThemeController && value.selectedTheme,
		decode: (value) => new ThemeController(value)
	}
};
