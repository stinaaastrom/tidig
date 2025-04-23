export const load = async ({ locals }) => {
	const response = await locals.client.Task_GetTaskList();
	const response2 = await locals.client.Report_GetUsersReport();
	return {
		tasks: response.items,

		tableRows: response2
	};
};
