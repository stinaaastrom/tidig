import { pgEnum, pgTable as table, primaryKey } from 'drizzle-orm/pg-core';
import { relations, type InferSelectModel } from 'drizzle-orm';
import * as t from 'drizzle-orm/pg-core';
import { createInsertSchema, createSelectSchema } from 'drizzle-zod';

export const taskStatusEnum = pgEnum('task_status', ['active', 'archived']);

export const taskStatusSwedish = (value: (typeof taskStatusEnum.enumValues)[number]) => {
	switch (value) {
		case 'active':
			return 'Aktiv';
		case 'archived':
			return 'Arkiverad';
	}
};

export const usersTable = table('users', {
	id: t.uuid('id').primaryKey().defaultRandom(),
	name: t.text('name').notNull()
});

export const tasksTable = table('tasks', {
	id: t.uuid('id').primaryKey().defaultRandom().notNull(),
	name: t.text('name').notNull(),
	activity: t.text('activity'),
	status: taskStatusEnum('status').notNull().default('active'),
	created: t.timestamp('created').notNull().defaultNow()
});

export const tasksRelations = relations(tasksTable, ({ many }) => ({
	members: many(usersToTasksTable),
	times: many(reportedTimesTable)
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

export const taskMonthMapping = table(
	'task_month_mapping',
	{
		taskId: t
			.uuid('task_id')
			.references(() => tasksTable.id)
			.notNull(),
		year: t.integer('year').notNull(),
		month: t.integer('month').notNull()
	},
	(t) => [primaryKey({ columns: [t.taskId, t.year, t.month] })]
);

export const taskMonthMappingRelations = relations(taskMonthMapping, ({ one }) => ({
	task: one(tasksTable, {
		fields: [taskMonthMapping.taskId],
		references: [tasksTable.id]
	})
}));

export const reportedTimesTable = table('reported_times', {
	id: t.uuid('id').primaryKey().defaultRandom(),
	date: t.date('date', { mode: 'string' }).notNull(),
	time: t.integer('time').notNull(),
	taskId: t.uuid('task_id').notNull()
});

export const reportedTimesRelations = relations(reportedTimesTable, ({ one }) => ({
	task: one(tasksTable, {
		fields: [reportedTimesTable.taskId],
		references: [tasksTable.id]
	})
}));

export const taskInsertSchema = createInsertSchema(tasksTable);
export const taskUpdateSchema = createInsertSchema(tasksTable);
export const taskSelectSchema = createSelectSchema(tasksTable);

export const userSelectSchema = createSelectSchema(usersTable);

export const timesSelectSchema = createSelectSchema(reportedTimesTable);

export type User = InferSelectModel<typeof usersTable>;
export type Task = InferSelectModel<typeof tasksTable>;
export type UserToTask = InferSelectModel<typeof usersToTasksTable>;
export type ReportedTime = InferSelectModel<typeof reportedTimesTable>;

export type TaskWithUsers = InferSelectModel<typeof tasksTable> & {
	created: Date;
	members: {
		user: User;
	}[];
};

export type TaskReportView = InferSelectModel<typeof tasksTable> & {
	members: {
		user: User;
	}[];
};
