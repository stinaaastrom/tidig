import { HTTP, JSON_INDENT } from '$lib';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, parent, url }) => {
	const { year } = await parent();
	const taskId = url.searchParams.get('task') || '';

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

		return {
			rows,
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
