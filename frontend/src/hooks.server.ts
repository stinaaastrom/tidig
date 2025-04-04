import { redirect, type Handle } from '@sveltejs/kit';

export const handle: Handle = async ({ event, resolve }) => {
	const response = await resolve(event, {
		preload: ({ type }) => {
			return type === 'font' || type === 'js' || type === 'css';
		}
	});

	// const sessionRes = await fetch('http://localhost:5142/session', {
	// 	headers: {
	// 		credentials: 'include',
	// 		Cookie: event.request.headers.get('Cookie') || ''
	// 	}
	// });

	// console.log(sessionRes);

	// if (sessionRes.status == 401 && !event.url.pathname.startsWith('/login')) {
	// 	// redirect(302, '/login');
	// }

	return response;
};
