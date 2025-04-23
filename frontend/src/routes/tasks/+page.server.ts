import { schemas } from '$lib/api';
import { fail } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	try {
		const page = Number(url.searchParams.get('p')) || 1;
		const pageSize = 10;
		const search = url.searchParams.get('q') || '';
		const userId = url.searchParams.get('u') || '';
		const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('s'));

		let response;

		if (locals.session.role === 'User') {
			response = await locals.client.Task_GetTaskList({
				queries: {
					page,
					pageSize,
					search,
					sortedBy,
					userId
				}
			});
		} else if (locals.session.role === 'Admin') {
			response = await locals.client.Task_GetAdminTaskList({
				queries: {
					page,
					pageSize,
					search,
					sortedBy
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
