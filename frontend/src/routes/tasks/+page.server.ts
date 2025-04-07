import { db } from '$lib/db';
import { type TaskWithUsers } from '$lib/db/schema';
import { asc, desc } from 'drizzle-orm';

export const load = async ({ url }) => {
	const limit = Number(url.searchParams.get('limit')) || 10;
	const skip = Number(url.searchParams.get('skip')) || 0;
	const filter = url.searchParams.get('sort') || 'created';
	const searchQuery = url.searchParams.get('searchQuery') || '';

	// Fetch all tasks with members and users
	const allTasks = (await db.query.tasksTable.findMany({
		with: {
			members: {
				with: {
					user: true
				}
			}
		}
	})) as TaskWithUsers[];

	// Define the total items and pages
	// This will be used for pagination
	// The total items will be the length of all tasks
	// The total pages will be the total items divided by the limit
	// The current page will be the skip divided by the limit
	const totalItems = allTasks.length;
	let totalPages = Math.ceil(totalItems / limit);
	let currentPage = Math.floor(skip / limit) + 1;

	let tasks: TaskWithUsers[];

	// If the filter is 'members', sort by member count
	// This will sort the tasks based on the number of members
	if (filter === 'members') {
		const allTasksWithMembers = allTasks.map((task) => ({
			...task,
			memberCount: task.members ? task.members.length : 0
		}));

		const sortedTasks = allTasksWithMembers.sort((a, b) => a.memberCount - b.memberCount);

		tasks = sortedTasks.slice(skip, skip + limit);
	} else {
		// If the filter is not 'members', sort by the specified filter
		let filteredTasks = (await db.query.tasksTable.findMany({
			with: {
				members: {
					with: {
						user: true
					}
				}
			},
			// Add the filter to the query
			// This will sort the tasks based on the filter
			// If the filter is 'created', sort by created date
			// If the filter is 'name', sort by name
			// If the filter is 'members', sort by member count
			// If the filter is not specified, sort by name
			// If the filter is not valid, sort by name
			orderBy: (tasks) => {
				if (filter === 'created') {
					return [desc(tasks[filter])];
				} else if (filter && filter in tasks) {
					return filter in tasks ? [asc(tasks[filter as keyof typeof tasks])] : [asc(tasks.name)];
				} else {
					return [asc(tasks.name)];
				}
			}
		})) as TaskWithUsers[];

		// If the search query is not empty, filter the tasks based on the search query
		if (searchQuery) {
			filteredTasks = filteredTasks.filter((task) => {
				const taskName = task.name.toLowerCase();
				const taskActivity = task.activity ? task.activity.toLowerCase() : '';
				const searchLower = searchQuery.toLowerCase();
				return taskName.includes(searchLower) || taskActivity.includes(searchLower);
			});

			// Update the total items and pages after filtering
			const totalFilteredItems = filteredTasks.length;
			totalPages = Math.ceil(totalFilteredItems / limit);
			currentPage = Math.floor(skip / limit) + 1;
		}

		// Update memory to include the filtered tasks
		tasks = filteredTasks.slice(skip, skip + limit);
	}

	return {
		tasks,
		pagination: {
			totalItems,
			totalPages,
			currentPage,
			limit,
			skip
		}
	};
};
