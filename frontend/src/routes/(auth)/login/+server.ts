import { redirect } from '@sveltejs/kit';
import { HTTP } from '$lib';
import { getParam } from '$lib/state.svelte.js';

export const GET = async ({ locals }) => {
	const path = getParam('path', '/');
	const authRequest = await locals.client.Auth_GetSSOUri({
		queries: { path }
	});
	const loginUri = authRequest.loginUri;
	redirect(HTTP.TEMPORARY_REDIRECT, loginUri);
};
