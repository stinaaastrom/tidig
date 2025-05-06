import { json } from '@sveltejs/kit';

// Server file for retrieving data for statistics page
export const GET = async ({ locals }) => {
	try {
		await locals.client.Debug_Seed();
		return json({ message: 'ok' });
	} catch {
		return json({ message: 'error' }, { status: 500 });
	}
};
