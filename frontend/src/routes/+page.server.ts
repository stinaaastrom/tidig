import { error, fail } from '@sveltejs/kit';
import { setError, superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { CalendarDate, today as getToday, parseDate } from '@internationalized/date';
import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';
import { z } from 'zod';
import { schemas, type TaskMonthView } from '$lib/api';
import { formatTime } from '$lib/components/times/utils.svelte';
import { getRequestEvent } from '$app/server';

const taskWithTimes = z.object({
	tasks: schemas.TaskMonthView.array(),
	year: z.number(),
	month: z.number(),

	// optional params
	taskId: z.string().optional()
});

export const load = async ({ locals, url }) => {
	let date: CalendarDate;
	try {
		// Try getting a date from params
		date = parseDate(url.searchParams.get('date') ?? getToday(TIMEZONE).toString());
	} catch {
		// Fallback to current month (also when)
		date = getToday(TIMEZONE);
	}

	try {
		const tasks = await locals.client.Time_GetMonthTimes({
			queries: {
				year: date.year,
				month: date.month
			}
		});

		const form = await superValidate(
			{ tasks, year: date.year, month: date.month },
			zod(taskWithTimes)
		);

		return {
			form
		};
	} catch (e) {
		console.error('Error fetching times:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av tider',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};

const formatTasks = (tasks: TaskMonthView[]) =>
	tasks.map((task) => ({
		...task,
		times: task.times.map((time) => ({
			...time,
			minutes: formatTime(time.minutes, false).value
		}))
	}));

export const actions = {
	registerTimes: async ({ request, locals }) => {
		const form = await superValidate(request, zod(taskWithTimes));
		if (!form.valid) {
			return fail(HTTP.BAD_REQUEST, { form });
		}

		// transform the string minutes (eg 24:55) back to numbers
		try {
			form.data.tasks = formatTasks(form.data.tasks);
			await locals.client.Time_SaveMonthTimes(form.data.tasks);
		} catch (error) {
			console.error('Error saving times:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, { message: 'Something went wrong', form });
		}
	},
	copyMonths: async ({ request, locals }) => {
		const form = await superValidate(request, zod(taskWithTimes));

		try {
			await locals.client.Task_CopyTaskMonths({
				month: form.data.month,
				year: form.data.year
			});
		} catch (error) {
			console.error('Error copying months:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, { message: 'Something went wrong', form });
		}
	},
	addTask: async (data) => {
		const { request, locals } = data;
		const form = await superValidate(request, zod(taskWithTimes));
		if (!form.valid || !form.data.taskId) {
			return fail(HTTP.BAD_REQUEST, { form });
		}

		// Save the current times before adding a new task
		await actions.registerTimes(data);

		try {
			await locals.client.Task_AddTaskMonth({
				month: form.data.month,
				year: form.data.year,
				taskId: form.data.taskId
			});

			return { form };
		} catch (error) {
			console.error('Error creating task:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, { message: 'Something went wrong', form });
		}
	},
	deleteTask: async (data) => {
		const { request, locals } = data;
		const form = await superValidate(request, zod(taskWithTimes));
		if (!form.valid || !form.data.taskId) {
			return fail(HTTP.BAD_REQUEST, { form });
		}

		// Save the current times before deleting a task
		await actions.registerTimes(data);

		try {
			await locals.client.Task_DeleteTaskMonth({
				month: form.data.month,
				year: form.data.year,
				taskId: form.data.taskId
			});

			return { form };
		} catch (error) {
			console.error('Error removing task:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, { message: 'Something went wrong', form });
		}
	}
};
