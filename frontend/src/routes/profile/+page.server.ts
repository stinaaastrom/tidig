import { schemas } from '$lib/api';

export const load = async ({ locals, url }) => {
	try {
		const page = Number(url.searchParams.get('currentPage')) || 1;
		const pageSize = 10;
		const search = url.searchParams.get('searchQuery') || '';
		const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));
		const liuId = url.searchParams.get('user');

		const response = await locals.client.Task_GetTaskList({
			queries: {
				page,
				pageSize,
				search,
				sortedBy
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
