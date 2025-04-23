import { json } from '@sveltejs/kit';

export const POST = async ({ locals, url }) => {
	//const data = await request.json();

    const taskId = url.searchParams.get('taskId') || '';

	try {
        await locals.client.User_AddFavourite( {
            taskId: taskId
        });
		return json({ message: 'Added favorite for the task' + taskId});
	} catch (error) {
		console.error('Error adding favorite for a task:', error);
		return json({ message: 'Error adding favorite for a task' }, { status: 500 });
	}
};

export const DELETE = async ({ locals, url }) => {
	//const data = await request.json();

    const taskId = url.searchParams.get('taskId') || '';
    //const setFavorite = url.searchParams.get('favorite') || '';

	try {
        await locals.client.User_RemoveFavourite( {
            taskId: taskId
        });
		return json({ message: 'Removed favorite for the task' + taskId});
	} catch (error) {
		console.error('Error removing favorite for a task:', error);
		return json({ message: 'Error removing favorite for a task' }, { status: 500 });
	}
};