import { schemas } from '$lib/api';

export const load = async ({ locals, url }) => {
	try {
		const page = Number(url.searchParams.get('currentPage')) || 1;
		const pageSize = 10;
		const search = url.searchParams.get('searchQuery') || '';
		const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));

		const response = await locals.client.Task_GetTaskList({
			queries: {
				page,
				pageSize,
				search,
				sortedBy
			}
		});
		return {
			tasks: response.tasks || [],
			totalPages: response.totalPages || 1
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: [],
			totalPages: 1
		};
	}
};
