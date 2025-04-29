import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url }) => {
	const page = Number(url.searchParams.get('page')) || 1;
	const pageSize = 10;
	const search = url.searchParams.get('search') || '';
	const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));
	const liuId = url.searchParams.get('user') || '';
	// const status = url.searchParams.get('filter') || 'all';

	// Checks so that you only can see your own tasklist with favourites
	if (locals.session.role === 'User') {
		if (liuId !== locals.session.liuId) {
			const redirectUrl = new URL(url);
			redirectUrl.searchParams.set('user', locals.session.liuId);
		}
	}

	const apiRoute =
		locals.session.role === 'Admin'
			? locals.client.Task_GetAdminTaskList
			: locals.client.Task_GetTaskList;

	try {
		const res = await apiRoute({
			queries: {
				page,
				pageSize,
				search,
				sortedBy,
				liuId
			}
		});

		return {
			tasks: res.items,
			totalPages: res.totalPages
		};
	} catch (e) {
		console.error('Error fetching tasks:', e);
		error(HTTP.INTERNAL_SERVER_ERROR, {
			message: 'Fel vid hämtning av uppgifter',
			json: JSON.stringify(e, null, JSON_INDENT)
		});
	}
};
