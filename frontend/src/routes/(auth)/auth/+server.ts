import { HTTP } from '$lib';
import { schemas } from '$lib/api/index.js';
import { redirect } from '@sveltejs/kit';

export const GET = async ({ url, cookies, locals }) => {
	const liuid = url.searchParams.get('liuid') ?? '';
	const role = schemas.Role.catch('User').parse(url.searchParams.get('role'));

	if (liuid === null) redirect(HTTP.TEMPORARY_REDIRECT, '/login');

	try {
		const session = await locals.client.Auth_Login({
			queries: {
				liuid,
				role
			}
		});
		const sessionId = session.sessionId;
		// cookies.set('session_id', sessionId, { path: '/' });
		cookies.set('session_id', sessionId, { 
			path: '/',
			domain: '.jakobtor.casa', // Notice the dot before domain name to include all subdomains
			sameSite: 'none',  // Required for cross-site cookies
			secure: true       // Required when sameSite is 'None'
		  });
	} catch (err) {
		console.error(err);
	}
	redirect(HTTP.TEMPORARY_REDIRECT, '/');
};
