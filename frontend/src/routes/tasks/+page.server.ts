import { schemas } from '$lib/api';

export const load = async ({ locals, url }) => {
	const page = Number(url.searchParams.get('page')) || 1;
	const pageSize = 10;
	const search = url.searchParams.get('search') || '';
	const userId = url.searchParams.get('user') || '';
	const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));

	const apiRoute =
		locals.session.role === 'Admin'
			? locals.client.Task_GetAdminTaskList
			: locals.client.Task_GetTaskList;

	const res = await apiRoute({
		queries: {
			page,
			pageSize,
			search,
			sortedBy,
			userId
		}
	});
	return {
		tasks: res.items,
		totalPages: res.totalPages
	};
};
