import { redirect, type Handle } from '@sveltejs/kit';

export const handle: Handle = async ({ event, resolve }) => {
	const response = await resolve(event, {
		preload: ({ type }) => {
			return type === 'font' || type === 'js' || type === 'css';
		}
	});

	const route = event.route.id ?? '';
	if (route.startsWith('/(auth)')) return response;

	const sessionRes = await fetch('http://localhost:5142/session', {
		headers: {
			Cookie: event.request.headers.get('Cookie') || ''
		}
	});

	if (sessionRes.status != 200) {
		redirect(302, '/login');
	}

	console.log(await sessionRes.json());
	return response;
};
