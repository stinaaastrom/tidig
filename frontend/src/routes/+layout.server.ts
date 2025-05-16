import { TIMEZONE } from '$lib';
import { ThemeController } from '$lib/state.svelte';
import { today } from '@internationalized/date';

export const load = async ({ cookies, locals }) => ({
	theme: new ThemeController(cookies.get('theme') ?? 'default'),
	session: locals.session,
	today: today(TIMEZONE)
});
