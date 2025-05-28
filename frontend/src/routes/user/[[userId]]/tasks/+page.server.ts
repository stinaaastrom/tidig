import { DEFAULT } from '$lib';
import { schemas } from '$lib/api';

export const load = async ({ params, locals, url }) => {
	const search = url.searchParams.get('search') ?? '';
	const page = Number(url.searchParams.get('page')) || 1;
	const pageSize = Number(url.searchParams.get('pageSize')) || DEFAULT.pageSize;
	const filteredBy = schemas.TaskFilteredBy.catch(DEFAULT.filteredBy).parse(
		url.searchParams.get('filter')
	);
	const sortedBy = schemas.TaskSortedBy.catch(DEFAULT.sortedBy).parse(url.searchParams.get('sort'));

	const userId = params.userId ?? locals.session.user.id;

	const tasks = await locals.client.Task_GetTaskList({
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
		tasks: tasks.items,
		totalPages: tasks.totalPages
	};
};
