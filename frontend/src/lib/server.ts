import { getRequestEvent } from '$app/server';
import { HTTP } from '$lib';
import { error } from '@sveltejs/kit';

/**
 * Checks if the user has admin privileges.
 * If the user is an admin, it returns true.
 * Otherwise, it throws an error with a 401 Unauthorized status.
 *
 * MUST BE RUN ON THE SERVER SIDE
 *
 * @throws {Error} If the user is not an admin, it throws a 401 Unauthorized error.
 */
export const adminRequired = (): void => {
	const request = getRequestEvent();

	if (request.locals.session.role === 'Admin') {
		return;
	}

	error(HTTP.UNAUTHORIZED, {
		message: 'Endast administratörer har tillgång till denna resurs'
	});
};
