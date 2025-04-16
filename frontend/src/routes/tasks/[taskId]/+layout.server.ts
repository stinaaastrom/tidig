export const load = async ({ params }) => {
	return {
		existingTask: params.taskId !== 'new',
		taskId: params.taskId
	};
};
