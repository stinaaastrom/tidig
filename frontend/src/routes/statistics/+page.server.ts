export const load = async ({ locals, cookies }) => {
	const theme = cookies.get('theme') ?? 'light'; // set theme to light if nothing was sent
	try {
		const response = await locals.client.Task_GetTaskList();
		
		return {
			tasks: response.items,
			theme
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: [],
			theme: theme
		};
	}
};
