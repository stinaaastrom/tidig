import { schemas } from '$lib/api';

export const load = async ({ locals, url }) => {
	try {
		const page = Number(url.searchParams.get('page')) || 1;
		const pageSize = 10;
		const search = url.searchParams.get('search') || '';
		const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));
		const liuId = url.searchParams.get('user') || '';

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
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: [],
			totalPages: 1
		};
	}
};
