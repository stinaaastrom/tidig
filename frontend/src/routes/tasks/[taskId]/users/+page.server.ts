import { HTTP, JSON_INDENT } from '$lib';
import { fail } from '@sveltejs/kit';
import { error } from '@sveltejs/kit';

export const load = async ({ params, locals }) => {
	try {
		const task = await locals.client.Task_GetTask({
			params: {
				id: params.taskId
			}
		});
		return {
			task
		};
	} catch (e) {
		console.error('Error fetching task:', error);
		error(HTTP.NOT_FOUND, {
			message: `Uppgiften med id '${params.taskId}' kunde inte hittas`,
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};

export const actions = {
	add: async ({ params, locals, request }) => {
		const data = await request.formData();
		// If userId is not provided, use the current user's id as default
		const userId = (data.get('userId') as string) ?? locals.session.user.id;

		try {
			await locals.client.Task_AddTaskMemebers({
				taskId: params.taskId,
				userId
			});
			return { message: 'Everything is ok' };
		} catch (error) {
			console.error('Error updating task:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, {
				message: 'Something went wrong'
			});
		}
	},
	remove: async ({ params, locals, request }) => {
		const data = await request.formData();
		// If userId is not provided, use the current user's id as default
		const userId = (data.get('userId') as string) ?? locals.session.user.id;

		try {
			await locals.client.Task_RemoveTaskMemebers({
				taskId: params.taskId,
				userId
			});
			return { message: 'Everything is ok' };
		} catch (error) {
			console.error('Error updating task:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, {
				message: 'Something went wrong'
			});
		}
	}
};
