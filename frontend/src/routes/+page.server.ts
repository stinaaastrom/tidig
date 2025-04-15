import { db } from '$lib/db';
import { taskMonthMapping, taskSelectSchema, timesSelectSchema } from '$lib/db/schema';
import { fail } from '@sveltejs/kit';
import { desc, and, eq } from 'drizzle-orm';
import { superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { z } from 'zod';
import { CalendarDate, today as getToday, parseDate } from '@internationalized/date';
import { schemas } from '$lib/api/index.js';

const taskWithTimesSelectSchema = taskSelectSchema.extend({
	times: timesSelectSchema
		.extend({
			time: z.string().regex(/^(\d+):([0-5][0-9])$|^$/, {
				message: 'Must be in HH:MM format or an empty string'
			})
		})
		.array()
});

const taskWithTimes = z.object({
	tasks: taskWithTimesSelectSchema.array(),
	year: z.number(),
	month: z.number()
});

const taskWithTimes2 = z.object({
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
		date = getToday('Europe/Stockholm');
	}

	const res = await locals.client.Time_GetMonthTimes({
		queries: {
			year: date.year,
			month: date.month
		}
	});

	const form = await superValidate(
		{ tasks: res, year: date.year, month: date.month },
		zod(taskWithTimes2)
	);
	const firstDayofMonth = date.set({ day: 1 });

	return {
		form,
		dateStart: firstDayofMonth.toString()
	};
};

export const actions = {
	registerTimes: async ({ request, locals }) => {
		const form = await superValidate(request, zod(taskWithTimes2));
		if (!form.valid) {
			return fail(400, { form });
		}

		try {
			await locals.client.Time_SaveMonthTimes(form.data.tasks);
		} catch (error) {
			console.error('Error saving times:', error);
			return fail(500, {
				message: 'Something went wrong',
				form
			});
		}

		// const tasks = form.data.tasks;
		// const times = tasks
		// 	.flatMap((task) =>
		// 		task.times.map((time) => ({
		// 			...time,
		// 			time: Number(time.time.split(':')[0]) * 60 + Number(time.time.split(':')[1])
		// 		}))
		// 	)
		// 	.filter((time) => time.time > 0);

		// await db
		// 	.insert(reportedTimesTable)
		// 	.values(times)
		// 	.onConflictDoUpdate({
		// 		target: reportedTimesTable.id,
		// 		// update the time if the date is the same
		// 		set: {
		// 			time: sql.raw(`excluded.${reportedTimesTable.time.name}`)
		// 		}
		// 	});
	},
	copyMonths: async ({ request }) => {
		const form = await superValidate(request, zod(taskWithTimes));

		const latestMapping = await db.query.taskMonthMapping.findFirst({
			orderBy: [desc(taskMonthMapping.year), desc(taskMonthMapping.month)]
		});

		if (!latestMapping) {
			return fail(400, { form });
		}

		// get all tasks for the latest month with mappings
		const tasks = await db.query.taskMonthMapping.findMany({
			where: and(
				eq(taskMonthMapping.year, latestMapping.year),
				eq(taskMonthMapping.month, latestMapping.month)
			)
		});

		// copy over the mappings to the new month
		await db
			.insert(taskMonthMapping)
			.values(
				tasks.map((task) => ({
					taskId: task.taskId,
					year: form.data.year,
					month: form.data.month
				}))
			)
			.onConflictDoNothing();
	}
};
