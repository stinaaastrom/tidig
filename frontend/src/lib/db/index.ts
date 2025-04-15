import { DATABASE_URL } from '$env/static/private';
import { drizzle } from 'drizzle-orm/node-postgres';
import {
	reportedTimesRelations,
	reportedTimesTable,
	taskMonthMapping,
	taskMonthMappingRelations,
	tasksRelations,
	tasksTable,
	usersRelations,
	usersTable,
	usersToTableRelations,
	usersToTasksTable
} from './schema';

export const db = drizzle(DATABASE_URL, {
	schema: {
		tasksTable,
		usersTable,
		usersToTasksTable,
		tasksRelations,
		usersRelations,
		usersToTableRelations,
		reportedTimesTable,
		reportedTimesRelations,
		taskMonthMapping,
		taskMonthMappingRelations
	}
});
