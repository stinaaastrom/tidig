import { HTTP, JSON_INDENT } from '$lib';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	try {
		const response = await locals.client.Task_GetTaskList();
		const profile_response = await locals.client.User_GetUser();
		// Get parameters from URL
		let year = url.searchParams.get('year') || new Date().getFullYear().toString();
		const taskId = url.searchParams.get('taskId') || '';

		if (isNaN(Number(year))) {
			// Incorrect year format in URL
			year = new Date().getFullYear().toString(); // Set to default value
		}

		if (taskId && year) {
			const times_list = await locals.client.Time_GetTimeDataYearTask({
				params: {
					year: year,
					taskId: taskId
				}
			});
			return {
				tasks: response.items,
				times_list: times_list,
				year: Number(year),
				selectedTaskId: taskId,
				profile: profile_response || null
			};
		}
		// On page load, show statistics for all tasks
		const times_list = await locals.client.Time_GetTimeDataYear({
			params: {
				year: year
			}
		});

		return {
			tasks: response.items,
			times_list: times_list,
			year: Number(year),
			selectedTaskId: null,
			profile: profile_response || null
		};
	} catch (e) {
		console.error('Error fetching tasks:');
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter' + ' json:' + JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
