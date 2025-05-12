import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';
import { error } from '@sveltejs/kit';
import { today } from '@internationalized/date';
// import { getNumberParam } from '$lib/params/server';

export const load = async ({ locals, url }) => {
	const year = Number(url.searchParams.get('year')) || today(TIMEZONE).year;
	const excludeEmpty = (url.searchParams.get('excludeEmpty') ?? 'true') === 'true';

	try {
		const rows = await locals.client.Report_GetTasksReport({
			queries: {
				year,
				excludeEmpty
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
