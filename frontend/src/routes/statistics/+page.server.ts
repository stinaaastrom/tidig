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
		const tasks = await locals.client.Task_GetTaskList();

		const times_list = await locals.client.Time_GetTimeDataYear({
			params: {
			  year: "2025"
			}
		  }
		);

		return {
			tasks,
			times_list
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: [],
			times_list: []
		};
	}
};
