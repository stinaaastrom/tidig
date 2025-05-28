import { DEFAULT, TIMEZONE } from '$lib';
import { ThemeController } from '$lib/state.svelte';
import { today } from '@internationalized/date';

export const load = async ({ cookies, locals }) => ({
	theme: new ThemeController(cookies.get('theme') ?? DEFAULT.theme),
	session: locals.session,
	today: today(TIMEZONE)
});
