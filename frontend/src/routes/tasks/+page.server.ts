import { schemas } from '$lib/api';
import { fail } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	try {
		const page = Number(url.searchParams.get('page')) || 1;
		const pageSize = 10;
		const search = url.searchParams.get('search') || '';
		const userId = url.searchParams.get('user') || '';
		const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));

		let response;

		if (userId === '') {
			response = await locals.client.Task_GetAdminTaskList({
				queries: {
					page,
					pageSize,
					search,
					sortedBy
				}
			});
		} else {
			response = await locals.client.Task_GetTaskList({
				queries: {
					page,
					pageSize,
					search,
					sortedBy,
					userId
				}
			});
		}

		return {
			tasks: response?.items || [],
			totalPages: response?.totalPages || 1
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return fail(500, {
			message: 'Something went wrong'
		});
	}
};
