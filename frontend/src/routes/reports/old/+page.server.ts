import { HTTP, JSON_INDENT } from '$lib';
import { adminRequired } from '$lib/server';
import { error } from '@sveltejs/kit';

export const load = async ({ locals }) => {
	adminRequired();

	try {
		const response = await locals.client.Task_GetTaskList();
		const response2 = await locals.client.Report_GetUsersReport();
		return {
			tasks: response.items,

			tableRows: response2
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
