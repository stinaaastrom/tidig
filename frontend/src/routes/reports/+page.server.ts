export const load = async ({ locals }) => {
	try {
		const response = await locals.client.Task_GetTaskList();
		return {
			tasks: response.items
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: []
		};
	}
};
