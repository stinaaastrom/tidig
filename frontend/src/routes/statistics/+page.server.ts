import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';
import { today } from '@internationalized/date';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	try {
		const response = await locals.client.Task_GetTaskList();
		const profile_response = await locals.client.User_GetUser();
		const all_users = await locals.client.User_GetUserList();
		const year:string = url.searchParams.get('year') || String(today(TIMEZONE).year);
		const taskId:string = url.searchParams.get('taskId') ?? '';
		const userId:string = url.searchParams.get('userId') ?? '';
		let times_list;
		if (taskId && userId) {
			const reportList = await locals.client.Report_GetTaskReport({
				queries: {
					year: Number(year)
				},
				params: {
					userId
				}
			});
			let times_list = [];
			for (const report of reportList){
				if (report.item.id === taskId){
					for (const monthTime of report.values){
						times_list.push({totalTimeHours:monthTime.minutes /60});
					}
				}
			}
		} else if(taskId){			
			times_list = await locals.client.Time_GetTimeDataYearTask({
				params: {
					year: year,
					taskId: taskId
				}
			});
		}else{
		// On page load, show statistics for all tasks
			times_list = await locals.client.Time_GetTimeDataYear({
				params: {
					year: year
				}
			});
		}
		return {
				tasks: response.items,
				times_list: times_list,
				users: all_users,
				year: Number(year),
				//selectedTaskId: null,
				profile: profile_response || null
			};
	} catch (e) {
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
