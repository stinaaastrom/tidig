import { getParam } from '$lib/state.svelte.js';
import { json } from '@sveltejs/kit';

export const POST = async ({ locals }) => {
	const taskId = getParam('taskId');

	if (!taskId) {
		return json({ error: 'Missing required query parameter: taskId' }, { status: 400 });
	}

	try {
		await locals.client.User_AddFavourite({
			taskId: taskId
		});
		return json({ message: `Added task to user favorites. TaskId: ${taskId}` });
	} catch (error) {
		console.error('Error adding task to user favorites:', error);
		return json({ message: 'Error adding task to user favorites' }, { status: 500 });
	}
};

export const DELETE = async ({ locals }) => {
	const taskId = getParam('taskId');

	if (!taskId) {
		return json({ error: 'Missing required query parameter: taskId' }, { status: 400 });
	}

	try {
		await locals.client.User_RemoveFavourite({
			taskId: taskId
		});
		return json({ message: `Removed task from user favorites. TaskId:${taskId}` });
	} catch (error) {
		console.error('Error removing task from user favorites:', error);
		return json({ message: 'Error removing task from user favorites' }, { status: 500 });
	}
};
