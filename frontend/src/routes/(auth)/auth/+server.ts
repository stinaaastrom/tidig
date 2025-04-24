import { schemas } from '$lib/api/index.js';
import { redirect } from '@sveltejs/kit';

export const GET = async ({ url, cookies, locals }) => {
	const code = url.searchParams.get('code');
	const path = url.searchParams.get('state') ?? '/';

	if (!code) redirect(302, '/login');

	try {
		const { sessionId } = await locals.client.Auth_CreateSession({
			queries: {
				code
			}
		});
		cookies.set('session_id', sessionId, { path: '/' });
	} catch (err) {
		console.error(err);
	}
	redirect(302, path);
};
