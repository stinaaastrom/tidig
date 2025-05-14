import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, url, params }) => {
    try {
        const search = url.searchParams.get('search') ?? '';
        const page = Number(url.searchParams.get('page')) || 1;
        const pageSize = 8;
        const filteredBy = schemas.TaskFilteredBy.catch('All').parse(url.searchParams.get('filter'));
        const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));

        const userId = params.userId ?? locals.session.user.id;

        const tasks = await locals.client.Task_GetTaskList({
            queries: {
                search,
                page,
                pageSize,
                filteredBy,
                sortedBy,
                userId
            }
        });
        const profile = await locals.client.User_GetUser({
            queries: {
                userId
            }
        });
        
        return {
            tasks: tasks.items || [],
            totalPages: tasks.totalPages || 1,
            profile
        };
    } catch (e) {
        error(HTTP.INTERNAL_SERVER_ERROR, {
            message: 'Fel vid hämtning av uppgifter',
            json: JSON.stringify(e, null, JSON_INDENT)
        });
    }
};
