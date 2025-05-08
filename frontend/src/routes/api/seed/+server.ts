import { json } from '@sveltejs/kit';

export const GET = async ({ locals }) => {
    try {
        await locals.client.Debug_Seed()
        return json({ message: 'Database seeded successfully' });
    } catch (error) {
        console.error('Error seeding database:', error);
        return json({ message: 'Error seeding database' }, { status: 500 });
    }
};
