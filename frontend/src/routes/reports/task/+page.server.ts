import { HTTP, JSON_INDENT } from '$lib';
// import { getParam } from '$lib/params/server.js';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, parent, url }) => {
	const { year } = await parent();
	// const taskId = getParam('taskId');
	const taskId = url.searchParams.get('taskId') ?? '';

	if (!taskId) {
		return {
			year
		};
	}

	try {
		const rows = await locals.client.Report_GetUserReport({
			queries: {
				year
			},
			params: {
				taskId
			}
		});

		const task = await locals.client.Task_GetTask({
			params: {
				id_string: taskId
			}
		});

		return {
			year,
			rows,
			task
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
