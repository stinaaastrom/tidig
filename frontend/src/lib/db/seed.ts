// import { db } from '.';
import 'dotenv/config';
import { drizzle } from 'drizzle-orm/node-postgres';
import {
	usersTable,
	tasksTable,
	reportedTimesTable,
	usersToTasksTable,
	taskStatusEnum
} from './schema';

const db = drizzle(process.env.DATABASE_URL!);

const names = [
	'Jane Doe',
	'John Smith',
	'Mike Johnson',
	'Emily Davis',
	'Chris Brown',
	'Jessica Taylor',
	'David Wilson',
	'Laura Garcia',
	'James Martinez',
	'Patricia Rodriguez',
	'Robert Lee',
	'Linda Walker',
	'William Hall',
	'Elizabeth Allen',
	'Charles Young',
	'Jessica Hernandez',
	'Joseph King',
	'Karen Wright',
	'Charles Scott',
	'Nancy Green',
	'Thomas Adams',
	'Christopher Baker',
	'Daniel Gonzalez',
	'Matthew Nelson',
	'Anthony Carter',
	'Mark Mitchell',
	'Donald Perez',
	'Steven Roberts',
	'Andrew Turner',
	'Paul Phillips',
	'Joshua Campbell',
	'Kevin Parker',
	'Brian Evans',
	'George Edwards',
	'Edward Collins',
	'Ronald Stewart',
	'Timothy Sanchez',
	'Jason Morris',
	'Jeffrey Rogers',
	'Ryan Reed'
];

const tasksNames = [
	'Project Kickoff',
	'Design Review',
	'Legacy System Migration',
	'Feature Development',
	'Bug Fixing',
	'Code Review',
	'Testing',
	'Deployment',
	'Documentation',
	'Client Meeting'
];
const activities = [
	'14091023',
	'68901312',
	'12345678',
	'98765432',
	'45678901',
	'23456789',
	'34567890',
	'56789012',
	'67890123',
	'78901234',
	'89012345'
];

const main = async () => {
	// Clear existing data to start fresh
	await db.delete(usersToTasksTable);
	await db.delete(reportedTimesTable);
	await db.delete(tasksTable);
	await db.delete(usersTable);

	// Create users
	const users = await db
		.insert(usersTable)
		.values(names.map((name) => ({ name })))
		.returning();

	const tasks = await db
		.insert(tasksTable)
		.values(
			tasksNames.map((name, index) => ({
				name,
				activity: activities[index],
				status: index % 2 === 0 ? taskStatusEnum.enumValues[0] : taskStatusEnum.enumValues[1], // Alternate between 'active' and 'archived'
				created: new Date(Date.now() - index * 24 * 60 * 60 * 1000) // Staggered creation dates
			}))
		)
		.returning();

	await db.insert(usersToTasksTable).values(
		users.map((user, index) => ({
			userId: user.id,
			taskId: tasks[index % tasks.length].id
		}))
	);

	await db.insert(reportedTimesTable).values(
		users.map((user, index) => ({
			date: new Date(Date.now() - index * 24 * 60 * 60 * 1000).toISOString().split('T')[0], // Staggered dates
			time: Math.floor(Math.random() * 240) + 1, // Random time between 1 and 240 minutes
			taskId: tasks[index % tasks.length].id,
			userId: user.id
		}))
	);

	console.log('Seed data inserted successfully');
};

export default main;

// Uncomment to run the seed script
main().catch(console.error);
