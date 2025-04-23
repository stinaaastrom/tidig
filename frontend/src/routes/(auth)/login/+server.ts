import { redirect } from '@sveltejs/kit';

export const GET = async ({ locals, url }) => {
	const path = url.searchParams.get('path') ?? '/';
	const authRequest = await locals.client.Auth_GetSSOUri({
		queries: { path }
	});
	const loginUri = authRequest.loginUri;
	redirect(302, loginUri);
};
