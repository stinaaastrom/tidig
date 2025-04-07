import { db } from '$lib/db';

export const load = async ({ url }) => {
	const profile = url.searchParams.get('profile') || '';

	const user = await db.query.usersTable.findFirst({
		where: (usersTable, { eq }) => eq(usersTable.id, profile),
		with: {
			tasks: {
				with: {
					task: true
				}
			}
		}
	});

	return {
		user
	};
};
