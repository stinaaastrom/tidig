import { fail, redirect } from '@sveltejs/kit';
import { superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { schemas, type TaskView } from '$lib/api/index.js';
import { today } from '@internationalized/date';

export const load = async ({ params, locals, url }) => {
	const userId = url.searchParams.get('user') || '';
	// Create a new task
	if (params.taskId == 'new') {
		const form = await superValidate(zod(schemas.TaskCreation.omit({ liuIds: true })));
		form.data.startDate = today('Europe/Stockholm').toString();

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

		const form = await superValidate(task, zod(schemas.TaskView));
		return {
			form,
			existingTask: true,
			members: task.users
		};
	} catch (error) {
		console.error('Error fetching task:', error);
		redirect(307, `/profile?user=${userId}`);
	}
};

export const actions = {
	update: async ({ request, params, locals, url }) => {
		const form = await superValidate(request, zod(schemas.TaskEdit));
		const userId = url.searchParams.get('user') || '';

		if (!form.valid) {
			console.log('Form is not valid:', form);
			return fail(400, { form });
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
			return fail(500, {
				message: 'Something went wrong',
				form
			});
		}

		// Successfully updated the task
		redirect(303, `/profile?user=${userId}`);
	},
	create: async ({ request, locals, url }) => {
		const form = await superValidate(request, zod(schemas.TaskCreation.omit({ liuIds: true })));
		const userId = url.searchParams.get('user') || '';

		if (!form.valid) {
			return fail(400, { form });
		}

		let task: TaskView;
		try {
			task = await locals.client.Task_CreateTask({
				activity: form.data.activity,
				name: form.data.name,
				startDate: form.data.startDate
			});
		} catch (error) {
			console.error('Error creating task:', error);
			return fail(500, {
				message: 'Something went wrong',
				form
			});
		}

		// Successfully created the task
		redirect(303, `/profile/${task.id}?user=${userId}`);
	}
};
