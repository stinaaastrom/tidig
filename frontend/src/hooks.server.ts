import type { Handle } from '@sveltejs/kit';

export const handle: Handle = async ({ event, resolve }) => {
	const response = await resolve(event, {
		preload: ({ type }) => {
			return type === 'font' || type === 'js' || type === 'css';
		}
	});

	// console.log(event.request.headers);
	fetch('http://localhost:5142/', {
		headers: {
			credentials: 'include',
			Cookie: event.request.headers.get('Cookie') || ''
		}
	});

	return response;
};
