export const load = async ({ locals }) => {
	try {
		const tasks = await locals.client.Task_GetTaskList();
		// const response = await locals.client.Task_GetTaskList();

		const times_list = await locals.client.Time_GetTimeDataYear({
			params: {
			  year: "2025"
			}
		  }
		);

		return {
			tasks, // tasks: response.items
			times_list
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: [],
			times_list: []
		};
	}
};
