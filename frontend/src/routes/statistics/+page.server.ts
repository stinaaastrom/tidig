import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';
import { getParam } from '$lib/state.svelte.js';
import { today } from '@internationalized/date';
import { error } from '@sveltejs/kit';

export const load = async ({ locals }) => {
	try {
		const response = await locals.client.Task_GetTaskList();
		const year = getParam('year', String(today(TIMEZONE).year));
		const taskId = getParam('taskId');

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
				selectedTaskId: taskId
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
			selectedTaskId: null
		};
	} catch (e) {
		console.error('Error fetching tasks:');
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: `Fel vid hämtning av uppgifter`,
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
