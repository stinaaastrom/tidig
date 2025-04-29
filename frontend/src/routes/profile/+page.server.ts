import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	try {
		const page = Number(url.searchParams.get('page')) || 1;
		const pageSize = 10;
		const search = url.searchParams.get('search') || '';
		const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));
		const liuId = url.searchParams.get('user') || '';
		// const status = url.searchParams.get('filter') || 'all';

		const response = await locals.client.Task_GetTaskList({
			queries: {
				page,
				pageSize,
				search,
				sortedBy,
				liuId
			}
		});
		return {
			tasks: response.items || [],
			totalPages: response.totalPages || 1,
			liuId: liuId
		};
	} catch (e) {
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
