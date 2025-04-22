import { redirect } from '@sveltejs/kit';

export const GET = async ({ url, cookies, locals }) => {
	const code = url.searchParams.get('code');
	if (!code) redirect(302, '/login');

	try {
		await locals.client.Auth_CreateSession({
			queries: {
				code
			}
		});
		cookies.set('session_id', '', { path: '/' });
	} catch (err) {
		console.error(err);
	}
	redirect(302, '/');
};
