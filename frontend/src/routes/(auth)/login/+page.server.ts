import { HTTP } from '$lib';
import { redirect } from '@sveltejs/kit';

export const load = async () => ({});

export const actions = {
	login: async ({ request }) => {
		const data = await request.formData();
		const liuid = data.get('liuid');
		const role = data.get('role');
		redirect(HTTP.FOUND, `/auth?liuid=${liuid}&role=${role}`);
	}
};
