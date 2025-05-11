import { HTTP, JSON_INDENT } from '$lib';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, parent, url }) => {
	const { year } = await parent();
	// const taskId = getParam('taskId');
	const user = url.searchParams.get('user') ?? '';

	// taskid is a list of task ids, so we need to split it
	// remove empty strings
	const userIds = user.split(',').filter(Boolean);

	try {
		const reports = await locals.client.Report_GetUsersTaskReport(userIds, {
			queries: {
				year
			}
		});

		return {
			year,
			reports,
			userIds,
			users: reports.map((report) => report.user)
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
