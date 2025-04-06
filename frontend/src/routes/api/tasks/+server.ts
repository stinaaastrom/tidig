import { db } from '$lib/db';
import { tasksTable } from '$lib/db/schema';
import { json } from '@sveltejs/kit';
import { ilike } from 'drizzle-orm';

export const GET = async ({ url }) => {
	const search = url.searchParams.get('search') || '';
	// const limit = url.searchParams.get('limit') || 10;
	const limit = 50;

	const tasks = await db.query.tasksTable.findMany({
		where: ilike(tasksTable.name, `%${search}%`),
		limit: limit
	});

	return json(tasks);
};
