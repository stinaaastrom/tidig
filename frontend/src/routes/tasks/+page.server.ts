export const load = async ({ locals, url }) => {
	// Get pagination parameters from URL query params
	const page = Number(url.searchParams.get('page')) || 1;
	const pageSize = Number(url.searchParams.get('limit')) || 10;

	// Calculate skip for our pagination object
	const skip = (page - 1) * pageSize;

	try {
		// Use the client method with its supported parameters
		const tasks = await locals.client.Task_GetTaskList();
		const totalItems = tasks.length;
		const totalPages = Math.ceil(totalItems / pageSize);
		return {
			tasks,
			pagination: {
				totalItems,
				totalPages,
				currentPage: page,
				limit: pageSize,
				skip
			}
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: [],
			pagination: {
				totalItems: 0,
				totalPages: 0,
				currentPage: 1,
				limit: pageSize,
				skip
			}
		};
	}
};
