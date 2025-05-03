import { json, type RequestHandler } from '@sveltejs/kit';

export const GET: RequestHandler = async ({ url, locals }) => {
	const search = url.searchParams.get('search') || '';
	// const limit = url.searchParams.get('limit') || 10;
	const limit = 5;

	try {
		const users = await locals.client.User_GetUserList({
			queries: {
				count: limit,
				search,
				taskId: '' // users in task are excluded
			}
		});
		return json(
			users.map((user) => ({
				id: user.id,
				liuId: user.liuId
			}))
		);
	} catch (error) {
		console.error('Error fetching users:', error);
		return json({ message: 'Error fetching users' }, { status: 500 });
	}
};
