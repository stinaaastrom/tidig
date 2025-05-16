import { HTTP, JSON_INDENT } from '$lib';
import { schemas } from '$lib/api';
import { error } from '@sveltejs/kit';
import { fail, superValidate } from 'sveltekit-superforms';
import { zod } from 'sveltekit-superforms/adapters';

export const load = async ({ parent }) => {
	try {
		const { user } = await parent();

		const form = await superValidate(user, zod(schemas.UserView));

		return {
			form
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
};
