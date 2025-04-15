// import { db } from '$lib/db';
// import type { TaskWithUsers, TaskReportView } from '$lib/db/schema';

// export const load = async () => {
// 	const tasks = (await db.query.tasksTable.findMany({
// 		with: {
// 			members: {
// 				with: {
// 					user: true
// 				}
// 			}
// 		}
// 	})) as TaskReportView[];
// 	// const tasks = await db.query.tasksTable.findMany();
// 	return {
// 		tasks: tasks
// 	};
// };


export const load = async ({ locals, url }) => {
	try {
		const tasks = await locals.client.Task_GetTaskList();

		return {
			tasks
		};
	} catch (error) {
		console.error('Error fetching tasks:', error);
		return {
			tasks: []
		};
	}
};