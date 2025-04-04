// import { db } from '$lib/db';
// import type { TaskWithUsers } from '$lib/db/schema';

export const load = async () => {
	// const tasks = (await db.query.tasksTable.findMany({
	// 	with: {
	// 		members: {
	// 			with: {
	// 				user: true
	// 			}
	// 		}
	// 	}
	// })) as TaskWithUsers[];
	const taskRes = await fetch('http://localhost:5142/tasks');
	const tasks = await taskRes.json();

	console.log(tasks);

	return {
		tasks: tasks
	};
};
