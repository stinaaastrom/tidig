import { json } from '@sveltejs/kit';

export const POST = async ({ request, params, locals }) => {
	const data = await request.json();

	const taskId = params.taskId;
	const { year, month } = data;

	try {
		await locals.client.Task_DeleteTaskMonth({
			month,
			year,
			taskId
		});
		return json({ message: 'Month removeed from task successfully.' });
	} catch (error) {
		console.error('Error removing month from task:', error);
		return json({ error: 'Failed to remove month tfrom task.' }, { status: 500 });
	}
};
