export const load = async ({ params }) => ({
		existingTask: params.taskId !== 'new',
		taskId: params.taskId
	});
