import { db } from '$lib/db';
import type { TaskWithUsers } from '$lib/db/schema';

export const load = async () => {
	const tasks = (await db.query.tasksTable.findMany({
		with: {
			members: {
				with: {
					user: true
				}
			}
		}
	})) as TaskWithUsers[];
	// const tasks = await db.query.tasksTable.findMany();
	return {
		tasks: tasks
	};
};

export const actions = {
	default: async (event) => {
		const data = await event.request.formData();
		console.log(data);
		return {
			success: true
		};
	}
};
