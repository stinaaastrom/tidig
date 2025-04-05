import { db } from '$lib/db';
import {
	reportedTimesTable,
	taskMonthMapping,
	taskSelectSchema,
	tasksTable,
	timesSelectSchema
} from '$lib/db/schema';
import { fail } from '@sveltejs/kit';
import { inArray, lt, sql, desc } from 'drizzle-orm';
import { and, gte, eq } from 'drizzle-orm';
import { superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { z } from 'zod';
import { CalendarDate, today as getToday, parseDate } from '@internationalized/date';
import { asc } from 'drizzle-orm';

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
	tasks: taskWithTimesSelectSchema.array()
});

export const load = async ({ url }) => {
	let date: CalendarDate;
	try {
		// Try getting a date from params
		date = parseDate(url.searchParams.get('date') ?? '');
	} catch {
		// Fallback to current month (also when)
		date = getToday('Europe/Stockholm');
	}

	const firstDayofMonth = date.set({ day: 1 });
	const lastDayofMonth = date.add({ months: 1 }).set({ day: 1 }).subtract({ days: 1 });

	const tasks = await db.query.tasksTable.findMany({
		with: {
			times: {
				where: and(
					gte(reportedTimesTable.date, firstDayofMonth.toString()),
					lt(reportedTimesTable.date, lastDayofMonth.toString())
				),
				orderBy: asc(reportedTimesTable.date)
			}
		},
		where: inArray(
			tasksTable.id,
			db
				.select({ taskId: taskMonthMapping.taskId })
				.from(taskMonthMapping)
				.where(and(eq(taskMonthMapping.year, date.year), eq(taskMonthMapping.month, date.month)))
		)
	});

	// Fill in missing dates for each task (requires one day for each month for each task)
	tasks.forEach((task) => {
		const taskDates = task.times.map((time) => time.date);
		const daysInMonth = lastDayofMonth.day;

		for (let day = 1; day <= daysInMonth; day++) {
			const date = firstDayofMonth.copy().set({ day: day });
			if (!taskDates.includes(date.toString())) {
				task.times.push({
					id: crypto.randomUUID(),
					time: 0,
					taskId: task.id,
					date: date.toString()
				});
			}
		}
		task.times = task.times.sort((a, b) => {
			const dateA = parseDate(a.date);
			const dateB = parseDate(b.date);
			return dateA.compare(dateB);
		});
	});

	// Convert time from minutes to HH:MM format
	const tasksWithFormattedTimes = tasks.map((task) => ({
		...task,
		times: task.times.map((time) => {
			if (time.time === 0) return { ...time, time: '' };
			const hours = Math.floor(time.time / 60)
				.toString()
				.padStart(2, '0');
			const minutes = (time.time % 60).toString().padStart(2, '0');
			return {
				...time,
				time: `${hours}:${minutes}`
			};
		})
	}));

	const form = await superValidate({ tasks: tasksWithFormattedTimes }, zod(taskWithTimes));

	return {
		form,
		dateStart: firstDayofMonth.toString()
	};
};

export const actions = {
	registerTimes: async ({ request }) => {
		const form = await superValidate(request, zod(taskWithTimes));
		if (!form.valid) {
			return fail(400, { form });
		}
		const tasks = form.data.tasks;
		const times = tasks
			.flatMap((task) =>
				task.times.map((time) => ({
					...time,
					time: Number(time.time.split(':')[0]) * 60 + Number(time.time.split(':')[1])
				}))
			)
			.filter((time) => time.time > 0);

		await db
			.insert(reportedTimesTable)
			.values(times)
			.onConflictDoUpdate({
				target: reportedTimesTable.id,
				// update the time if the date is the same
				set: {
					time: sql.raw(`excluded.${reportedTimesTable.time.name}`)
				}
			});
	},
	copyMonths: async ({ request }) => {
		const data = await request.formData();
		const date = data.get('date');
		const [year, month, day] = date.split('-');

		const latestMapping = await db.query.taskMonthMapping.findFirst({
			orderBy: [desc(taskMonthMapping.year), desc(taskMonthMapping.month)]
		});

		if (!latestMapping) {
			return fail(400);
		}

		// get all tasks for the latest mapping, it should be the same year and month
		const tasks = await db.query.taskMonthMapping.findMany({
			where: and(
				eq(taskMonthMapping.year, latestMapping.year),
				eq(taskMonthMapping.month, latestMapping.month)
			)
		});

		// insert the same mappings for the new month
		await db
			.insert(taskMonthMapping)
			.values(
				tasks.map((task) => ({
					taskId: task.taskId,
					year: Number(year),
					month: Number(month)
				}))
			)
			.onConflictDoNothing();
	}
};
