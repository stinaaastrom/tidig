import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
// import { getNumberParam, getParam } from '$lib/params/server';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	const search = url.searchParams.get('search') ?? '';
	const mytasks = url.searchParams.get('mytasks') ?? '';
	const page = Number(url.searchParams.get('page')) || 1;
	const pageSize = 10;
	const filteredBy = schemas.TaskFilteredBy.catch('All').parse(url.searchParams.get('filter'));
	const sortedBy = schemas.TaskSortedBy.catch('FavouriteAsc').parse(url.searchParams.get('sort'));
	const liuId = url.searchParams.get('user') ?? '';

	// Checks so that you only can see your own tasklist with favourites
	if (locals.session.role === 'User' && liuId && liuId !== locals.session.user.liuId) {
		error(HTTP.UNAUTHORIZED, {
			message: 'Endast administratörer kan se andras användares uppgifter'
		});
	}
	let apiRoute = null;
	if (mytasks === 'true') {
		apiRoute = locals.client.Task_GetTaskList;
	} else {
		apiRoute =
			locals.session.role === 'Admin'
				? locals.client.Task_GetAdminTaskList
				: locals.client.Task_GetTaskList;
	}

	try {
		const res = await apiRoute({
			queries: {
				search,
				page,
				pageSize,
				filteredBy,
				sortedBy,
				liuId
			}
		});

		return {
			tasks: res.items,
			totalPages: res.totalPages,
			filteredBy,
			sortedBy
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
