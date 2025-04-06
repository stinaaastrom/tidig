import { BACKEND_URL } from '$env/static/private';

export const load = async ({ request }) => {
	// const tasks = (await db.query.tasksTable.findMany({
	// 	with: {
	// 		members: {
	// 			with: {
	// 				user: true
	// 			}
	// 		}
	// 	}
	// })) as TaskWithUsers[];

	const taskRes = await fetch(`${BACKEND_URL}/tasks`, {
		headers: {
			credentials: 'include',
			Cookie: request.headers.get('Cookie') || ''
		}
	});
	const tasks = await taskRes.json();

	console.log(tasks);

	return {
		tasks: tasks
	};
};
