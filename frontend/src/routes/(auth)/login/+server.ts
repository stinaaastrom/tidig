import { redirect } from '@sveltejs/kit';

export const GET = async ({ locals }) => {
	const authRequest = await locals.client.Auth_GetSSOUri();
	const loginUri = authRequest.loginUri;
	redirect(302, loginUri);
};
