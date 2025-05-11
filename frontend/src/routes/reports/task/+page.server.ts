import { HTTP, JSON_INDENT } from '$lib';
// import { getParam } from '$lib/params/server.js';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, parent, url }) => {
	const { year } = await parent();
	// const taskId = getParam('taskId');
	const taskId = url.searchParams.get('task') ?? '';

	// taskid is a list of task ids, so we need to split it
	// remove empty strings
	const taskIds = taskId.split(',').filter(Boolean);

	try {
		const reports = await locals.client.Report_GetTasksUserReport(taskIds, {
			queries: {
				year
			}
		});

		return {
			year,
			reports,
			taskIds,
			tasks: reports.map((report) => report.task)
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
