import { HTTP, JSON_INDENT } from '$lib';
// import { getParam } from '$lib/params/server';
import { adminRequired } from '$lib/server';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, parent, url }) => {
	adminRequired();

	const { year } = await parent();
	// const userId = getParam('userId');
	const userId = url.searchParams.get('userId') ?? '';

	if (!userId) {
		return {
			year
		};
	}

	try {
		const rows = await locals.client.Report_GetTaskReport({
			queries: {
				year
			},
			params: {
				userId
			}
		});

		const user = await locals.client.User_GetUser({
			queries: {
				userId
			}
		});
		return {
			year,
			rows,
			user
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
