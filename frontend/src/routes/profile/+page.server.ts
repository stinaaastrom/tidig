export const load = async ({ locals }) => {
	try {
		const [session, tasks] = await Promise.all([
			locals.client.Auth_GetSession(),
			locals.client.Task_GetTaskList()
		]);

		return {
			session,
			tasks
		};
	} catch (error) {
		console.error('Error loading data:', error);
		return {
			session: null,
			tasks: []
		};
	}
};
