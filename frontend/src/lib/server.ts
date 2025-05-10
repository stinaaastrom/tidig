import { getRequestEvent } from '$app/server';
import { HTTP } from '$lib';
import { error } from '@sveltejs/kit';

export const adminRequired = () => {
	const request = getRequestEvent();

	if (request.locals.session.role === 'Admin') {
		return true;
	}

	error(HTTP.UNAUTHORIZED, {
		message: 'Endast administratörer har tillgång till denna resurs'
	});
};
