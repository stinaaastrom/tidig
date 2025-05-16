import { adminRequired } from '$lib/server';

export const load = async ({ params, locals }) => {
	if (params.taskId === 'new') {
		adminRequired();

		return {
			taskId: params.taskId
		};
	}

	const task = await locals.client.Task_GetTask({
		params: {
			id: params.taskId
		}
	});

	return {
		taskId: params.taskId,
		task
	};
};
