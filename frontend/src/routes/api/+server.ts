import { json } from '@sveltejs/kit';

export const GET = async ({ locals }) => {
	await locals.client.Debug_Seed();
	return json({ message: 'Seeded database' });
};
