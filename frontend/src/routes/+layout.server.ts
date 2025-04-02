import type { Theme } from '$lib/types.js';

export const load = async ({ cookies }) => {
	const theme = (cookies.get('theme') as Theme) || 'default';
	return {
		theme
	};
};
