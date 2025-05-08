import { ThemeController } from '$lib/state.svelte';
import { CalendarDate, parseDate } from '@internationalized/date';
import type { Transport } from '@sveltejs/kit';

// https://svelte.dev/docs/kit/hooks#Universal-hooks-transport
export const transport: Transport = {
	ThemeController: {
		encode: (value) => value instanceof ThemeController && value.selectedTheme,
		decode: (value) => new ThemeController(value)
	},
	CalendarDate: {
		encode: (value) => value instanceof CalendarDate && value.toString(),
		decode: (value) => parseDate(value)
	}
};
