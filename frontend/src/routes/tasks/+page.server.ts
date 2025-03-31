import { db } from '$lib/db';
import { type TaskWithUsers } from '$lib/db/schema';
import { asc } from 'drizzle-orm';


export const load = async ({ url }) => {
	const filter = url.searchParams.get('sort');
	console.log(filter);
	const tasks = (await db.query.tasksTable.findMany({
		with: {
			members: {
				with: {
					user: true
				}
			}
		},
		orderBy: (tasks) => {
			if (filter === 'members') {
				return [asc(tasks.members ?? tasks.name)];
			} else {
			return [asc(tasks[filter] ?? tasks.name)]};},
	})) as TaskWithUsers[];
	
	return {
		tasks: tasks
	};
};
