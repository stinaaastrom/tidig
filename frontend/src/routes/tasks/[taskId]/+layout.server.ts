import { adminRequired } from '$lib/server.js';

export const load = async ({ params }) => {
	if (params.taskId === 'new') {
		adminRequired();
	}

	return {
		existingTask: params.taskId !== 'new',
		taskId: params.taskId
	};
};
