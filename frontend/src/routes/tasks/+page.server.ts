export const load = async ({ locals, url }) => {
	try {
		const currentPage = Number(url.searchParams.get('currentPage')) || 1;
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

		const response = await locals.client.Task_GetTaskList({
			queries: {
				page: currentPage,
				pageSize: 10,
				search: searchParam,
				sortedBy: sortQuery
			}
		});
		console.log('tasks:', response.tasks.length);
		console.log('TotalPages:', response.totalPages);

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
