import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
// import { getNumberParam, getParam } from '$lib/params/server';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	const search = url.searchParams.get('search') ?? '';
	const mytasks = url.searchParams.get('mytasks') ?? '';
	const page = Number(url.searchParams.get('page')) || 1;
	const pageSize = 10;
	const filteredBy = schemas.TaskFilteredBy.catch('Active').parse(url.searchParams.get('filter'));
	const sortedBy = schemas.TaskSortedBy.catch('StartDateDesc').parse(url.searchParams.get('sort'));
	const userId = url.searchParams.get('user') ?? '';

	// Checks so that you only can see your own tasklist with favourites
	if (locals.session.role === 'User' && userId && userId !== locals.session.user.liuId) {
		error(HTTP.UNAUTHORIZED, {
			message: 'Endast administratörer kan se andras användares uppgifter'
		});
	}
	const apiRoute =
		locals.session.role === 'User' || mytasks === 'true'
			? locals.client.Task_GetTaskList
			: locals.client.Task_GetAdminTaskList;

	try {
		const res = await apiRoute({
			queries: {
				search,
				page,
				pageSize,
				filteredBy,
				sortedBy,
				userId
			}
		});

		return {
			tasks: res.items,
			totalPages: res.totalPages
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
