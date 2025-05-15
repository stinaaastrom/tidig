import { fail, redirect } from '@sveltejs/kit';
import { superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { schemas, type TaskView } from '$lib/api/index.js';
import { today } from '@internationalized/date';
import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';
import { error } from '@sveltejs/kit';
import { adminRequired } from '$lib/server.js';

const schema = zod(schemas.TaskEdit.omit({ taskId: true }));
export const load = async ({ params, locals }) => {
	// Create a new task
	if (params.taskId === 'new') {
		const form = await superValidate(schema);
		form.data.startDate = today(TIMEZONE).toString();

		return {
			form,
			existingTask: false,
			members: []
		};
	}

	// Edit an existing task
	try {
		const task = await locals.client.Task_GetTask({
			params: {
				id_string: params.taskId
			}
		});

		const form = await superValidate(task, schema);
		return {
			form,
			existingTask: true,
			members: task.users
		};
	} catch (e) {
		console.error('Error fetching task:');
		error(HTTP.NOT_FOUND, {
			message: `Uppgiften med id ${params.taskId} kunde inte hittas`,
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};

export const actions = {
	update: async ({ request, params, locals }) => {
		adminRequired();

		const form = await superValidate(request, schema);

		if (!form.valid) {
			console.error('Form is not valid:', form);
			return fail(HTTP.BAD_REQUEST, { form });
		}

		try {
			await locals.client.Task_UpdateTask({
				taskId: params.taskId,
				activity: form.data.activity,
				name: form.data.name,
				startDate: form.data.startDate,
				endDate: form.data.endDate
			});
		} catch (error) {
			console.error('Error updating task:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, {
				message: 'Something went wrong',
				form
			});
		}
		redirect(HTTP.FOUND, `/tasks`);
	},
	create: async ({ request, locals }) => {
		adminRequired();

		const form = await superValidate(request, schema);

		if (!form.valid) {
			return fail(HTTP.BAD_REQUEST, { form });
		}

		let task: TaskView;
		try {
			task = await locals.client.Task_CreateTask({
				activity: form.data.activity ?? '',
				name: form.data.name ?? '',
				startDate: form.data.startDate
			});
		} catch (error) {
			console.error('Error creating task:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, {
				message: 'Something went wrong',
				form
			});
		}

		// Successfully created the task
		redirect(HTTP.FOUND, `/tasks/${task.id}/users`);
	},
	favorite: async ({ locals, params }) => {
		try {
			await locals.client.User_AddFavourite({
				taskId: params.taskId
			});
		} catch (error) {
			console.error('Error adding task to favorites:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, {
				message: 'Something went wrong'
			});
		}

		return {
			message: `Added task to user favorites. TaskId: ${params.taskId}`
		};
	},
	unfavorite: async ({ params, locals }) => {
		try {
			await locals.client.User_RemoveFavourite({
				taskId: params.taskId
			});
		} catch (error) {
			console.error('Error removing task from favorites:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, {
				message: 'Something went wrong'
			});
		}

		return {
			message: `Removed task from user favorites. TaskId:${params.taskId}`
		};
	}
};
