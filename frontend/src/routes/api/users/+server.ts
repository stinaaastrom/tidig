import { db } from '$lib/db';
import { usersTable } from '$lib/db/schema';
import { json, type RequestHandler } from '@sveltejs/kit';
import { ilike } from 'drizzle-orm';

export const GET: RequestHandler = async ({ url }) => {
	const search = url.searchParams.get('search') || '';
	// const limit = url.searchParams.get('limit') || 10;
	const limit = 10;

	const users = await db.query.usersTable.findMany({
		where: ilike(usersTable.name, `%${search}%`),
		limit: limit
	});
	return json(users);
};
