import { db } from '$lib/db';
import { tasksTable, taskUpdateSchema } from '$lib/db/schema.js';
import { fail, redirect } from '@sveltejs/kit';
import { superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';
import { taskInsertSchema } from '$lib/db/schema.js';
import { eq } from 'drizzle-orm';

export const load = async ({ params }) => {
	// Create a new task
	if (params.taskId == 'new') {
		const form = await superValidate(zod(taskInsertSchema));
		// default created date to now
		form.data.created = new Date();

		return {
			form,
			existingTask: false,
			members: []
		};
	}

	// Edit an existing task
	const task = await db.query.tasksTable.findFirst({
		where: (tasksTable, { eq }) => eq(tasksTable.id, params.taskId),
		with: {
			members: {
				with: {
					user: true
				}
			}
		},
		orderBy: (tasksTable, { desc }) => desc(tasksTable.created)
	});

	if (!task) {
		redirect(307, '/tasks');
	}

	const form = await superValidate(task, zod(taskUpdateSchema));

	return {
		form,
		existingTask: true,
		members: task.members.map((member) => member.user).filter((user) => user !== null)
	};
};

export const actions = {
	update: async ({ request, params }) => {
		const form = await superValidate(request, zod(taskUpdateSchema));

		if (!form.valid) {
			return fail(400, { form });
		}

		const res = await db
			.update(tasksTable)
			.set({
				name: form.data.name,
				activity: form.data.activity,
				status: form.data.status,
				created: form.data.created
			})
			.where(eq(tasksTable.id, params.taskId));

		if (!res) {
			return fail(500, {
				message: 'Something went wrong'
			});
		}

		redirect(303, '/tasks');
	},
	create: async ({ request }) => {
		const form = await superValidate(request, zod(taskInsertSchema));

		if (!form.valid) {
			return fail(400, { form });
		}

		const res = await db
			.insert(tasksTable)
			.values({
				name: form.data.name,
				activity: form.data.activity,
				status: 'active',
				created: form.data.created
			})
			.returning();

		if (!res) {
			return fail(500, {
				message: 'Something went wrong'
			});
		}

		redirect(303, `/tasks/${res[0].id}?tab=members`);
	}
};
