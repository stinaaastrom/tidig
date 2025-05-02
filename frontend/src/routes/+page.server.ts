import { error, fail } from '@sveltejs/kit';
import { superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { z } from 'zod';
import { CalendarDate, today as getToday, parseDate } from '@internationalized/date';
import { schemas } from '$lib/api/index.js';
import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';

const taskWithTimes = z.object({
	tasks: schemas.TaskMonthView.array(),
	year: z.number(),
	month: z.number()
});

export const load = async ({ url, locals }) => {
	let date: CalendarDate;
	try {
		// Try getting a date from params
		date = parseDate(url.searchParams.get('date') ?? '');
	} catch {
		// Fallback to current month (also when)
		date = getToday(TIMEZONE);
	}

	try {
		const res = await locals.client.Time_GetMonthTimes({
			queries: {
				year: date.year,
				month: date.month
			}
		});
		const form = await superValidate(
			{ tasks: res, year: date.year, month: date.month },
			zod(taskWithTimes)
		);

		const firstDayofMonth = date.set({ day: 1 });

		return {
			form,
			dateStart: firstDayofMonth.toString()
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
