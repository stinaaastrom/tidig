import { db } from '$lib/db';
import type { TaskWithUsers, TaskReportView } from '$lib/db/schema';

export const load = async () => {
	const tasks = (await db.query.tasksTable.findMany({
		with: {
			members: {
				with: {
					user: true
				}
			}
		}
	})) as TaskReportView[];
	// const tasks = await db.query.tasksTable.findMany();
	return {
		tasks: tasks
	};
};
