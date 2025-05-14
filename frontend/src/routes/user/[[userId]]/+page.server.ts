import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
import { error } from '@sveltejs/kit';
import { fail, superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';

export const load = async ({ locals, url, params }) => {
    try {
        const search = url.searchParams.get('search') ?? '';
        const page = Number(url.searchParams.get('page')) || 1;
        const pageSize = 8;
        const filteredBy = schemas.TaskFilteredBy.catch('All').parse(url.searchParams.get('filter'));
        const sortedBy = schemas.TaskSortedBy.catch('NameDesc').parse(url.searchParams.get('sort'));

        const userId = params.userId ?? locals.session.user.id;

        // const tasksQuery = locals.client.Task_GetTaskList({
        //     queries: {
        //         search,
        //         page,
        //         pageSize,
        //         filteredBy,
        //         sortedBy,
        //         userId
        //     }
        // });
        // const userQuery = locals.client.User_GetUser({
        //     queries: {
        //         userId
        //     }
        // });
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
        const user  = await locals.client.User_GetUser({
            queries: {
                userId
            }
        });
        // fetch tasks and user data in parallel
        // const [tasks, user] = await Promise.all([tasksQuery, userQuery]);

        const form = await superValidate(user, zod(schemas.UserView));
        
        return {
            tasks: tasks.items,
            totalPages: tasks.totalPages || 1,
            form,
        };
    } catch (e) {
        error(HTTP.INTERNAL_SERVER_ERROR, {
            message: 'Fel vid hämtning av uppgifter',
            json: JSON.stringify(e, null, JSON_INDENT)
        });
    }
};


export const actions = {
    default: async ({ request, locals }) => {
        const form = await superValidate(request, zod(schemas.UserEdit));

        if (!form.valid) {
            console.error('Form is not valid:', form);
            return fail(HTTP.BAD_REQUEST, { form });
        }

        try {
            await locals.client.User_UpdateUser(form.data);
            return {
                form
            };
        } catch (e) {
            console.error('Error updating user:', e);
            return fail(HTTP.INTERNAL_SERVER_ERROR, {
                message: 'Something went wrong',
                form
            });
        }
    }
}