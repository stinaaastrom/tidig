import { HTTP, JSON_INDENT } from '$lib';
import { error } from '@sveltejs/kit';

export const load = async ({ params, locals }) => {
	try {
		const task = await locals.client.Task_GetTask({
			params: {
				// TODO: change to string taskId in db
				id_string: params.taskId
			}
		});
		return {
			users: task.users
		};
	} catch (e) {
		console.error('Error fetching task:', error);
		error(HTTP.NOT_FOUND, {
			message: `Uppgiften med id '${params.taskId}' kunde inte hittas`,
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
