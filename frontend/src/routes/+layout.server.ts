import { ThemeController } from '$lib/state.svelte';

export const load = async ({ cookies, locals }) => {
	const theme = new ThemeController(cookies.get('theme') ?? 'default');
	const sessionId = cookies.get('session_id');
	// console log all cookies
	console.log('Cookies:', cookies.getAll());
	return {
		theme,
		session: locals.session,
		sessionId
	};
};
