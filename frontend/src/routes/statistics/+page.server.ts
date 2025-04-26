export const load = async ({ locals, url }) => {
	const response = await locals.client.Task_GetTaskList();
	const year = url.searchParams.get('year') || (new Date()).getFullYear().toString();

	console.log('year', year);

	const times_list = await locals.client.Time_GetTimeDataYear({
		params: {
			year
		}
	});

	

	return {
		tasks: response.items,
		times_list,
		year,
		taskId: ''
	};

};
