// import { getParam } from '$lib/params/server';
import { json } from '@sveltejs/kit';

export const GET = async ({ locals, url, params }) => {
	// const search = getParam('search', '');
	const search = url.searchParams.get('search') ?? '';
	const limit = 10;

	try {
		const users = await locals.client.Task_TaskUserSearch({
			queries: {
				count: limit,
				taskId: params.taskId, // users in task are excluded
				search,
			}
		});
		return json(users);
	} catch (error) {
		console.error('Error fetching users:', error);
		return json({ message: 'Error fetching users' }, { status: 500 });
	}
};
