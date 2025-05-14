import { HTTP, JSON_INDENT } from '$lib';
import { error } from '@sveltejs/kit';

export const load = async ({ locals, params }) => {
    // const { year } = await parent();
    const year = 2025
    const taskId = params.taskId;
    // const taskId = getParam('taskId');
    // taskid is a list of task ids, so we need to split it
    // const taskIds = (url.searchParams.get('task') ?? '').split(',').filter(Boolean);
    // const excludeEmpty = (url.searchParams.get('excludeEmpty') ?? 'true') === 'true';

    try {
        const reports = await locals.client.Report_GetTasksUserReport([taskId], {
            queries: {
                year,
            }
        });

        return {
            task: reports[0].entity,
            rows: reports[0].rows,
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
