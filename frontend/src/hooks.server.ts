import { redirect, type Handle } from '@sveltejs/kit';
import { sequence } from '@sveltejs/kit/hooks';
import { BACKEND_URL } from '$env/static/private';

const preLoad: Handle = async ({ event, resolve }) => {
	const response = await resolve(event, {
		preload: ({ type }) => {
			return type === 'font' || type === 'js' || type === 'css';
		}
	});
	return response;
};

const security: Handle = async ({ event, resolve }) => {
	const route = event.route.id ?? '';
	if (route.startsWith('/(auth)')) return resolve(event);

	const sessionRes = await fetch(`${BACKEND_URL}/session`, {
		headers: {
			Cookie: event.request.headers.get('Cookie') || ''
		}
	});

	if (sessionRes.status != 200) {
		redirect(302, '/login');
	}

	console.log(await sessionRes.json());
	return resolve(event);
};

export const handle = sequence(preLoad, security);
