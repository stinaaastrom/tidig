import { redirect } from '@sveltejs/kit';
import { HTTP } from '$lib';
// import { getParam } from '$lib/params/server';

export const GET = async ({ locals, url }) => {
	// const path = getParam('path', '/');
	const path = url.searchParams.get('path') ?? '/';
	const authRequest = await locals.client.Auth_GetSSOUri({
		queries: { path }
	});
	const loginUri = authRequest.loginUri;
	redirect(HTTP.TEMPORARY_REDIRECT, loginUri);
};
