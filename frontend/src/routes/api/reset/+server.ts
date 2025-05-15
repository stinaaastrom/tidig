import { json } from '@sveltejs/kit';

export const GET = async ({ locals }) => {
	try {
		await locals.client.Debug_Reset();
		return json({ message: 'Database reset successfully' });
	} catch (error) {
		console.error('Error resetting database:', error);
		return json({ message: 'Error resetting database' }, { status: 500 });
	}
};
