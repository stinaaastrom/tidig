import { db } from '$lib/db';
import { usersToTasksTable } from '$lib/db/schema';
import { json } from '@sveltejs/kit';
import { eq, and } from 'drizzle-orm';

export const POST = async ({ request, params }) => {
	const data = await request.json();

	const taskId = params.taskId;
	const { userId } = data;

	console.log('taskId', taskId);
	console.log('userId', userId);

	// Check if the user is already assigned to the task
	const existingAssignment = await db.query.usersToTasksTable.findFirst({
		where: and(eq(usersToTasksTable.taskId, taskId), eq(usersToTasksTable.userId, userId))
	});

	if (existingAssignment) {
		return json({ message: 'User is already assigned to this task.' });
	}

	// Assign the user to the task
	await db.insert(usersToTasksTable).values({
		taskId: taskId,
		userId: userId
	});
	return json({ message: 'User assigned to task successfully.' });
};
