// import { getParam } from '$lib/params/server';
import { TIMEZONE } from '$lib';
import { today } from '@internationalized/date';
import { json } from '@sveltejs/kit';

export const GET = async ({ locals, url }) => {
    // const search = getParam('search', '');
    const search = url.searchParams.get('search') ?? '';
    const year = Number(url.searchParams.get('year') ?? today(TIMEZONE).year);
    const month = Number(url.searchParams.get('month') ?? today(TIMEZONE).month);
    const limit = 5;

    try {
        const users = await locals.client.Time_TimesTaskSearch({
            queries: {
                count: limit,
                search,
                month,
                year,
            }
        });
        return json(users);
    } catch (error) {
        console.error('Error fetching users:', error);
        return json({ message: 'Error fetching users' }, { status: 500 });
    }
};
