import { db } from '$lib/db';
import { usersToTasksTable } from '$lib/db/schema';
import { json } from '@sveltejs/kit';
import { eq, and } from 'drizzle-orm';

export const POST = async ({ request, params }) => {
	const data = await request.json();

	const taskId = params.taskId;
	const { userId } = data;

	// Check if the user is already assigned to the task
	const existingAssignment = await db.query.usersToTasksTable.findFirst({
		where: and(eq(usersToTasksTable.taskId, taskId), eq(usersToTasksTable.userId, userId))
	});

	if (!existingAssignment) {
		return json({ message: 'User is not assigned to this task.' });
	}

	// Remove the user from the task
	await db
		.delete(usersToTasksTable)
		.where(and(eq(usersToTasksTable.taskId, taskId), eq(usersToTasksTable.userId, userId)));
	return json({ message: 'User removed from task successfully.' });
};
