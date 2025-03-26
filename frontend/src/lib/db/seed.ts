// import { db } from '.';
import 'dotenv/config';
import { drizzle } from 'drizzle-orm/node-postgres';
import { usersTable, tasksTable, reportedTimesTable, usersToTasksTable } from './schema';

const db = drizzle(process.env.DATABASE_URL!);

const main = async () => {
	// Clear existing data to start fresh
	await db.delete(usersToTasksTable);
	await db.delete(reportedTimesTable);
	await db.delete(tasksTable);
	await db.delete(usersTable);

	// Create users
	const users = await db
		.insert(usersTable)
		.values([{ name: 'John Doe' }, { name: 'Jane Smith' }, { name: 'Mike Johnson' }])
		.returning();

	// Create tasks
	const tasks = await db
		.insert(tasksTable)
		.values([
			{
				name: 'Project Kickoff',
				activity: 'Initial project planning',
				status: 'active',
				created: new Date()
			},
			{
				name: 'Design Review',
				activity: 'Review design mockups',
				status: 'active',
				created: new Date()
			},
			{
				name: 'Legacy System Migration',
				activity: 'Migrate old system data',
				status: 'archived',
				created: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000) // 30 days ago
			}
		])
		.returning();

	// Assign users to tasks
	await db.insert(usersToTasksTable).values([
		{ userId: users[0].id, taskId: tasks[0].id },
		{ userId: users[1].id, taskId: tasks[0].id },
		{ userId: users[2].id, taskId: tasks[1].id }
	]);

	// Add reported times
	await db.insert(reportedTimesTable).values([
		{
			date: new Date(),
			time: 120, // 2 hours
			taskId: tasks[0].id
		},
		{
			date: new Date(Date.now() - 24 * 60 * 60 * 1000), // 1 day ago
			time: 90, // 1.5 hours
			taskId: tasks[1].id
		}
	]);

	console.log('Seed data inserted successfully');
};

export default main;

// Uncomment to run the seed script
main().catch(console.error);
