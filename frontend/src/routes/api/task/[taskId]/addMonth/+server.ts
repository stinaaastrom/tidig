import { db } from '$lib/db';
import { taskMonthMapping } from '$lib/db/schema';
import { json } from '@sveltejs/kit';

export const POST = async ({ request, params }) => {
	const data = await request.json();

	const taskId = params.taskId;
	const { year, month } = data;

	// Add the month to the task, if it exists do nothing
	await db
		.insert(taskMonthMapping)
		.values({
			taskId: taskId,
			year: year,
			month: month
		})
		.onConflictDoNothing();

	return json({ message: 'User assigned to task successfully.' });
};
