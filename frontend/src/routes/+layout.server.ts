import { ThemeController } from '$lib/state.svelte';

export const load = async ({ cookies, locals }) => ({
		theme: new ThemeController(cookies.get('theme') ?? 'default'),
		session: locals.session
	});
