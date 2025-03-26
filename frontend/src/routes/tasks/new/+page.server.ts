import { db } from '$lib/db';
import { tasksTable } from '$lib/db/schema.js';
import { redirect } from '@sveltejs/kit';

export const actions = {
	default: async ({ request }) => {
		const data = await request.formData();

		const name = data.get('name');
		const activity = data.get('activity');
		const date = data.get('date');

		if (!name || !activity || !date) {
			return {
				success: false,
				error: 'Please fill in all fields'
			};
		}

		const res = await db.insert(tasksTable).values({
			name: name.toString(),
			activity: activity.toString(),
			status: 'active',
			created: new Date(date.toString())
		});

		if (!res) {
			return {
				success: false,
				error: 'Something went wrong'
			};
		}

		redirect(303, '/tasks');
	}
};
