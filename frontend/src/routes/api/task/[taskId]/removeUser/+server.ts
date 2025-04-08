import { json } from '@sveltejs/kit';

export const POST = async ({ request, params, locals }) => {
	const data = await request.json();

	const taskId = params.taskId;
	const { userId } = data;

	try {
		await locals.client.Task_RemoveTaskMemebers({
			taskId: Number(taskId),
			// TODO: change to string taskId in db
			liuId: userId
		});
		return json({ message: 'Task member added successfully.' });
	} catch (error) {
		console.error('Error adding task member:', error);
		return json({ message: 'Error adding task member' }, { status: 500 });
	}
};
