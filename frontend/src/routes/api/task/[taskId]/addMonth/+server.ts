import { json } from '@sveltejs/kit';

export const POST = async ({ request, params, locals }) => {
	const data = await request.json();

	const taskId = params.taskId;
	const { year, month } = data;

	try {
		await locals.client.Task_AddTaskMonth({
			month,
			year,
			taskId
		});
		return json({ message: 'Month added to task successfully.' });
	} catch (error) {
		console.error('Error adding month to task:', error);
		return json({ error: 'Failed to add month to task.' }, { status: 500 });
	}
};
