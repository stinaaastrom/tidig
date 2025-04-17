// import { db } from '$lib/db';
// import type { TaskWithUsers } from '$lib/db/schema';

// export const load = async () => {
// 	const tasks = (await db.query.tasksTable.findMany({
// 		with: {
// 			members: {
// 				with: {
// 					user: true
// 				}
// 			}
// 		}
// 	})) as TaskWithUsers[];
// 	return {
// 		tasks: tasks
// 	};
// };

export const load = async ({ locals }) => {
	try {
		const response = await locals.client.Task_GetTaskList();
		return {
			tasks: response.tasks || []
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: []
		};
	}
};
