import { HTTP } from '$lib';
import { getParam } from '$lib/state.svelte.js';
import { error, redirect } from '@sveltejs/kit';

export const GET = async ({ cookies, locals }) => {
	const code = getParam('code');
	const path = getParam('state', '/');

	if (!code) redirect(HTTP.TEMPORARY_REDIRECT, '/login');

	try {
		const { sessionId } = await locals.client.Auth_CreateSession({
			queries: {
				code
			}
		});

		cookies.set('session_id', sessionId, { path: '/' });
	} catch (err) {
		console.error(err);
		error(HTTP.UNAUTHORIZED);
	}

	redirect(HTTP.TEMPORARY_REDIRECT, path);
};
