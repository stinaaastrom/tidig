import { HTTP } from '$lib';
// import { getParam } from '$lib/params/server';
import { error, redirect } from '@sveltejs/kit';

export const GET = async ({ cookies, locals, url }) => {
	// const code = getParam('code');
	// const path = getParam('state', '/');
	const code = url.searchParams.get('code');
	const path = url.searchParams.get('state') ?? '/';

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
