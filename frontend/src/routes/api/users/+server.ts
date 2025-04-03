import { db } from '$lib/db';
import { usersTable } from '$lib/db/schema';
import { json } from '@sveltejs/kit';
import { exists, ilike, inArray } from 'drizzle-orm';
import { eq, and } from 'drizzle-orm';
import { usersToTasksTable } from '$lib/db/schema';

export const GET = async ({ url }) => {
	const search = url.searchParams.get('search') || '';
	// const limit = url.searchParams.get('limit') || 10;
	const limit = 5;

	const users = await db.query.usersTable.findMany({
		where: ilike(usersTable.name, `%${search}%`),
		limit: limit
	});
	return json(users);
};

export const POST = async ({ request }) => {
	const data = await request.json();

	const { taskIds } = data;

	const users = await db.query.usersTable.findMany({
		where: exists(
			db
				.select()
				.from(usersToTasksTable)
				.where(
					and(
						eq(usersToTasksTable.userId, usersTable.id),
						inArray(usersToTasksTable.taskId, taskIds)
					)
				)
		)
	});

	return json(users);
};
