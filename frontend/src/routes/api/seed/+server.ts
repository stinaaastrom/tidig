import { json } from '@sveltejs/kit';

export const GET = async ({ locals }) => {
    try {
        await locals.client.Debug_Seed()
        return json({ message: 'Seeded database successfully' });
    } catch (error) {
        console.error('Error seeding database:', error);
        return json({ error: 'Failed to seed database' }, { status: 500 });
    }
};
