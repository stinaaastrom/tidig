export const load = async ({ locals }) => {
	try {
		const tasks = await locals.client.Task_GetTaskList();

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
