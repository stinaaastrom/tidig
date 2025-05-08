import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
import { getNumberParam, getParam } from '$lib/state.svelte.js';
import { error } from '@sveltejs/kit';

export const load = async ({ locals }) => {
	try {
		const search = getParam('search', '');
		const page = getNumberParam('page', 1);
		const pageSize = 8;
		const filteredBy = schemas.TaskFilteredBy.catch('All').parse(getParam('filter'));
		const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(getParam('sort'));
		const liuId = getParam('user', '');

		const response = await locals.client.Task_GetTaskList({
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
			tasks: response.items || [],
			totalPages: response.totalPages || 1,
			filteredBy,
			sortedBy,
			liuId
		};
	} catch (e) {
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
