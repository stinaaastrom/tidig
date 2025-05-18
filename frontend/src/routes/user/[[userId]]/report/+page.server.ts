import { HTTP, JSON_INDENT, TIMEZONE } from '$lib';
import { adminRequired } from '$lib/server.js';
import { today } from '@internationalized/date';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url, parent }) => {
	adminRequired();

	const { user } = await parent();

	const year = Number(url.searchParams.get('year')) || today(TIMEZONE).year;
	const excludeEmpty = (url.searchParams.get('excludeEmpty') ?? 'true') === 'true';

	try {
		const reports = await locals.client.Report_GetUsersTaskReport([user.id], {
			queries: {
				year,
				excludeEmpty
			}
		});

		return {
			rows: reports?.[0]?.rows ?? [],
			user,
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
