// import { getParam } from '$lib/params/server';
import { json } from '@sveltejs/kit';

export const GET = async ({ locals, url }) => {
	// const search = getParam('search', '');
	const search = url.searchParams.get('search') ?? '';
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
