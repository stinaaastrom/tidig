import { BACKEND_URL } from '$env/static/private';
import { HTTP } from '$lib';
import { createApiClient } from '$lib/api';
import { type Handle, redirect } from '@sveltejs/kit';
import { sequence } from '@sveltejs/kit/hooks';

// This function preloads resources like fonts, JavaScript, and CSS files. Results in faster page loads
const preLoad: Handle = async ({ event, resolve }) => {
	const response = await resolve(event, {
		preload: ({ type }) => type === 'font' || type === 'js' || type === 'css'
	});
	return response;
};

// This function adds the client that fetches to the backend
// and sets the credentials to include cookies from the request headers.
const setClient: Handle = async ({ event, resolve }) => {
	event.locals.client = createApiClient(BACKEND_URL, {
		axiosConfig: {
			headers: {
				Cookie: event.request.headers.get('Cookie') || ''
			}
		}
	});
	return await resolve(event);
};

const security: Handle = async ({ event, resolve }) => {
	const route = event.route.id ?? '';

	event.locals.session = {
		role: 'User',
		user: {
			id: 'test',
			liuId: 'test',
			name: 'Test Testsson',
			email: 'test@example.com',
			employmentPercentage: 100
		}
	};
	// If the route is for authentication, we skip the security check
	if (route.startsWith('/(auth)')) return resolve(event);

	try {
		event.locals.session = await event.locals.client.Auth_GetSession();
	} catch {
		// If the session is not valid, we redirect to the login page
		redirect(HTTP.TEMPORARY_REDIRECT, `/login?path=${event.url.pathname}`);
	}

	return resolve(event);
};

export const handle = sequence(preLoad, setClient, security);
