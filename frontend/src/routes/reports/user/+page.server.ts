import { HTTP, JSON_INDENT } from '$lib';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, parent, url }) => {
	const { year } = await parent();
	// const taskId = getParam('taskId');
	// taskid is a list of task ids, so we need to split it
	const userIds = (url.searchParams.get('user') ?? '').split(',').filter(Boolean);
	const excludeEmpty = (url.searchParams.get('excludeEmpty') ?? 'true') === 'true';

	try {
		const reports = await locals.client.Report_GetUsersTaskReport(userIds, {
			queries: {
				year,
				excludeEmpty
			}
		});

		return {
			year,
			reports,
			users: reports.map((report) => report.entity)
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
