import { HTTP, JSON_INDENT } from '$lib';
import { error } from '@sveltejs/kit';
import { today } from '@internationalized/date';

export const load = async ({ locals, url }) => {
	const year = Number(url.searchParams.get('year')) || today('Europe/Stockholm').year;

	try {
		const rows = await locals.client.Report_GetTasksReport({
			queries: {
				year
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
