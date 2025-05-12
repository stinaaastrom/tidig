import { HTTP, JSON_INDENT } from '$lib';
import { adminRequired } from '$lib/server';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, parent }) => {
	adminRequired();

	const { year } = await parent();

	try {
		const rows = await locals.client.Report_GetUsersReport({
			queries: {
				year
			}
		});
		console.log(rows);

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
