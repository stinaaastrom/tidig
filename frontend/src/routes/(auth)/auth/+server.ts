import { redirect } from '@sveltejs/kit';

export const GET = async ({ url, cookies, locals }) => {
	const liuid: string = url.searchParams.get('liuid') ?? '';
	const roleParam: string = url.searchParams.get('role') ?? '';

	console.log(url);

	if (liuid == null) redirect(302, '/login');

	try {
		let role: 0 | 1 = 0;
		if (roleParam == 'admin') role = 1;

		const session = await locals.client.Auth_Login({
			queries: {
				liuid,
				role
			}
		});
		const sessionId = session.sessionId;
		cookies.set('session_id', sessionId, { path: '/' });
	} catch (err) {
		console.error(err);
	}
	redirect(302, '/');
};
