import { ThemeController } from '$lib/state.svelte';

export const load = async ({ cookies, locals }) => {
	const theme = new ThemeController(cookies.get('theme') ?? 'default');
	return {
		theme,
		session: locals.session
	};
};
