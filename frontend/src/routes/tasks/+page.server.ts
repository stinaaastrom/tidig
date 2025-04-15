export const load = async ({ locals, url }) => {
    try {
        const skip = Number(url.searchParams.get("skip")) || 1;
        const limit = Number(url.searchParams.get("pageSize")) || 20;
        const searchParam = url.searchParams.get("search") || "";
		const sortParam = url.searchParams.get("sort") || "";

        // Map sort string to enum value
        const sortMap: Record<string, 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7> = { //8 | 9> = {
            nameAsc: 0,
            nameDesc: 1,
            activityAsc: 2,
            activityDesc: 3,
            StartDateAsc: 4,
            StartDateDesc: 5,
            endDateAsc: 6,
            endDateDesc: 7
            // usersAsc: 6,
            // usersDesc: 7,
			// favoriteAsc: 8,
			// favoriteDesc: 9,
        };

		const sortQuery = sortMap[sortParam] ?? undefined;

        const tasks = await locals.client.Task_GetTaskList({
            queries: {
                page : skip,
                pageSize : limit,
                search : searchParam,
                sortedBy : sortQuery,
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