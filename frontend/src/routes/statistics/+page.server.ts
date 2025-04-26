export const load = async ({ locals, url }) => {
	try {
		const response = await locals.client.Task_GetTaskList();
		// Get parameters from URL
		const year = url.searchParams.get('year') || (new Date()).getFullYear().toString();
		const taskId = url.searchParams.get('taskId') || ''; // if taskId is missing, return to start screen for statistics page
		
		if (taskId && year) {
			const times_list = await locals.client.Time_GetTimeDataYearTask({
				params: {
					year: year,
					taskId: taskId
				}
			});
			console.log("taskid:", taskId);
			/*const selectedTask = await locals.client.Task_GetTask({
				params: {
					id_string: taskId
				}
			})*/
			
			return { // get with data.___ in +page.svelte
				tasks: response.items,
				times_list: times_list,
				year: Number(year), // TODO: handle error if year string is not valid i.e. "20ab"
				//task: selectedTask
			};
		} else {
			// On page load, show statistics for all tasks
			const times_list = await locals.client.Time_GetTimeDataYear({
				params: {
					year: year
				}
			});
			return {
				tasks: response.items,
				times_list: times_list,
				year: Number(year), // TODO: handle error if year string is not valid i.e. "20ab"
				//task: null
			};
		} 
	} catch (error) {
		console.error('Error fetching tasks:');//, error);
		return {
			tasks: [],
			times_list: [],
			year: (new Date()).getFullYear(),
		};
	}
};
