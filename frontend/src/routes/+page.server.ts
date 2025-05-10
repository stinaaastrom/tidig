import { error, fail } from '@sveltejs/kit';
import { setError, superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { CalendarDate, today as getToday, parseDate } from '@internationalized/date';
import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';
import { z } from 'zod';
import { schemas } from '$lib/api';
import { formatTime } from '$lib/components/times/utils.svelte';

const taskWithTimes = z.object({
	tasks: schemas.TaskMonthView.array(),
	year: z.number(),
	month: z.number()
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

export const actions = {
	registerTimes: async ({ request, locals }) => {
		const form = await superValidate(request, zod(taskWithTimes));
		if (!form.valid) {
			return fail(HTTP.BAD_REQUEST, { form });
		}

		form.data.tasks.forEach((task, taskIndex) => {
			task.times.forEach((time, timeIndex) => {
				try {
					// Convert time string to number
					task.times[timeIndex].minutes = formatTime(time.minutes, false).value;
				} catch {
					console.error('Invalid time format:', time.minutes);
					setError(form, `tasks[${taskIndex}].times[${timeIndex}].minutes`, 'Invalid time format');
				}
			});
		});

		if (!form.valid) {
			return fail(HTTP.BAD_REQUEST, { form });
		}

		// transform the string minutes (eg 24:55) back to numbers
		try {
			await locals.client.Time_SaveMonthTimes(form.data.tasks);
		} catch (error) {
			console.error('Error saving times:', error);
			return fail(HTTP.INTERNAL_SERVER_ERROR, {
				message: 'Something went wrong',
				form
			});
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
			return fail(HTTP.INTERNAL_SERVER_ERROR, {
				message: 'Something went wrong',
				form
			});
		}
	}
};
