import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
// import { getNumberParam, getParam } from '$lib/params/server';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	try {
		// const search = getParam('search', '');
		// const page = getNumberParam('page', 1);
		const search = url.searchParams.get('search') ?? '';
		const page = Number(url.searchParams.get('page')) || 1;
		const pageSize = 8;
		// const filteredBy = schemas.TaskFilteredBy.catch('All').parse(getParam('filter'));
		// const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(getParam('sort'));
		// const liuId = getParam('user', '');
		const filteredBy = schemas.TaskFilteredBy.catch('All').parse(url.searchParams.get('filter'));
		const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));
		const liuId = url.searchParams.get('user') ?? '';

		const tasks = await locals.client.Task_GetTaskList({
			queries: {
				search,
				page,
				pageSize,
				filteredBy,
				sortedBy,
				liuId
			}
		});
		const profile_response = await locals.client.User_GetUser();
		return {
			tasks: tasks.items || [],
			totalPages: tasks.totalPages || 1,
			filteredBy,
			sortedBy,
			liuId,
			profile: profile_response
		};
	} catch (e) {
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
