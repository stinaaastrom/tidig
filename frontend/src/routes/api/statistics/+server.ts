import { json } from '@sveltejs/kit';


// Server file for retrieving data for statistics page
export const GET = async ({ locals, url }) => {
	try {
        const taskId = url.searchParams.get('taskId') || '';
        let times_list;
        if (!taskId) {
            // Get total time for all tasks
            times_list = await locals.client.Time_GetTimeDataYear({
                params: {
                  year: "2025"
                }
              }
            );
        } else {
            // Get time for one task
            times_list = await locals.client.Time_GetTimeDataYearTask({
                params: {
                  year: "2025",
                  taskId: taskId
                }
              }
            );
        }
        return json(times_list);
	} catch (error) {
        console.error('Error fetching monthly task information for statistics:', error);
		return json({ error: 'Failed to fetch monthly task information' }, { status: 500 });
	}
};
