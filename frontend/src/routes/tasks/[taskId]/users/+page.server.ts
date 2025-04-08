export const load = async ({ params, locals }) => {
	const task = await locals.client.Task_GetTask({
		params: {
			// TODO: change to string taskId in db
			id: Number(params.taskId)
		}
	});

	return {
		users: task.users
	};
};
