import { pgEnum, pgTable as table, primaryKey } from 'drizzle-orm/pg-core';
import { relations, type InferSelectModel } from 'drizzle-orm';
import * as t from 'drizzle-orm/pg-core';

export const taskStatusEnum = pgEnum('task_status', ['active', 'archived']);

export const usersTable = table('users', {
	id: t.uuid('id').primaryKey().defaultRandom(),
	name: t.text('name').notNull()
});

export const tasksTable = table('tasks', {
	id: t.uuid('id').primaryKey().defaultRandom(),
	name: t.text('name').notNull(),
	activity: t.text('activity').notNull(),
	status: taskStatusEnum('status').notNull(),
	created: t.timestamp('created').notNull()
});

export const tasksRelations = relations(tasksTable, ({ many }) => ({
	members: many(usersToTasksTable)
}));

export const usersRelations = relations(usersTable, ({ many }) => ({
	tasks: many(usersToTasksTable)
}));

export const usersToTasksTable = table(
	'task_members',
	{
		userId: t.uuid('user_id').references(() => usersTable.id),
		taskId: t.uuid('task_id').references(() => tasksTable.id)
	},
	(t) => [primaryKey({ columns: [t.userId, t.taskId] })]
);

export const usersToTableRelations = relations(usersToTasksTable, ({ one }) => ({
	task: one(tasksTable, {
		fields: [usersToTasksTable.taskId],
		references: [tasksTable.id]
	}),
	user: one(usersTable, {
		fields: [usersToTasksTable.userId],
		references: [usersTable.id]
	})
}));

export const reportedTimesTable = table('reported_times', {
	id: t.uuid('id').primaryKey().defaultRandom(),
	date: t.timestamp('date').notNull(),
	time: t.integer('time').notNull(),
	taskId: t.uuid('task_id').references(() => tasksTable.id)
});

export type User = InferSelectModel<typeof usersTable>;
export type Task = InferSelectModel<typeof tasksTable>;
export type UserToTask = InferSelectModel<typeof usersToTasksTable>;
export type ReportedTime = InferSelectModel<typeof reportedTimesTable>;

export type TaskWithUsers = InferSelectModel<typeof tasksTable> & {
	members: {
		user: User;
	}[];
};
