
export const load = async ({ locals, url }) => {
	try {
		const response = await locals.client.Task_GetTaskList();

		const today = new Date();
		const this_year = today.getFullYear().toString();
		// On page load, show statistics for all tasks
		const times_list = await locals.client.Time_GetTimeDataYear({
			params: {
			  year: this_year
			}
		  }
		);

		return {
			tasks: response.items,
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
