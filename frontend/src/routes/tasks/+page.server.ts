import { DEFAULT, HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	const search = url.searchParams.get('search') ?? '';
	const mytasks = url.searchParams.get('mytasks') ?? '';
	const page = Number(url.searchParams.get('page')) || 1;
	const userId = url.searchParams.get('user') ?? '';

	const pageSize = Number(url.searchParams.get('pageSize')) || DEFAULT.pageSize;
	const filteredBy = schemas.TaskFilteredBy.catch(DEFAULT.filteredBy).parse(
		url.searchParams.get('filter')
	);
	const sortedBy = schemas.TaskSortedBy.catch(DEFAULT.sortedBy).parse(url.searchParams.get('sort'));
	const apiRoute =
		mytasks === 'true' ? locals.client.Task_GetTaskList : locals.client.Task_GetAdminTaskList;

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
