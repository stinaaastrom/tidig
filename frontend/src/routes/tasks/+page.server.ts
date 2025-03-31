import { db } from '$lib/db';
import { type TaskWithUsers } from '$lib/db/schema';
import { asc } from 'drizzle-orm';

export const load = async ({ url }) => {
	console.log(url.searchParams.get('sort'));

	const tasks = (await db.query.tasksTable.findMany({
		with: {
			members: {
				with: {
					user: true
				}
			}
		},
		orderBy: (tasks) => [asc(tasks.activity)]
	})) as TaskWithUsers[];
	return {
		tasks: tasks
	};
};
