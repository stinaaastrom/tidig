export const load = async ({ locals, url }) => {
	try {
		const currentPage = Number(url.searchParams.get('currentPage')) || 1;
		const pageSize = 4;
		const searchParam = url.searchParams.get('searchQuery') || '';
		const sortParam = url.searchParams.get('sort') || '';

		// Map sort string to enum value
		const sortMap: Record<string, 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10> = {
			nameAsc: 0,
			nameDesc: 1,
			activityAsc: 2,
			activityDesc: 3,
			startDateAsc: 4,
			startDateDesc: 5,
			statusAsc: 6,
			statusDesc: 7,
			favouriteAsc: 8,
			UsersAsc: 9,
			UsersDesc: 10
		};

		const sortQuery = sortMap[sortParam] ?? undefined;

		const tasks = await locals.client.Task_GetTaskList({
			queries: {
				page: currentPage,
				pageSize: pageSize,
				search: searchParam,
				sortedBy: sortQuery
			}
		});

		return {
			tasks
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: []
		};
	}
};
