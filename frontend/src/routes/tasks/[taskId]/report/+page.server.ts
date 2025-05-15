import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';
import { adminRequired } from '$lib/server.js';
import { today } from '@internationalized/date';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, params, url }) => {
	adminRequired();

	const year = Number(url.searchParams.get('year')) || today(TIMEZONE).year;
	const excludeEmpty = (url.searchParams.get('excludeEmpty') ?? 'true') === 'true';
	const taskId = params.taskId;

	try {
		const reports = await locals.client.Report_GetTasksUserReport([taskId], {
			queries: {
				year,
				excludeEmpty
			}
		});

		const task = await locals.client.Task_GetTask({
			params: {
				id_string: taskId
			}
		});

		return {
			rows: reports?.[0]?.rows ?? [],
			task,
			year
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
