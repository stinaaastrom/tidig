import { json } from '@sveltejs/kit';

export const GET = async ({ url, locals }) => {
	const search = url.searchParams.get('search') || '';
	// const limit = url.searchParams.get('limit') || 10;
	// const limit = 50;

	try {
		const tasks = await locals.client.Task_GetTaskList({
			queries: {
				search
			}
		});
		return json(tasks);
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return json({ error: 'Failed to fetch tasks' }, { status: 500 });
	}
};
