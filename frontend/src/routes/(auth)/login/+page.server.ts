import { redirect, type Actions } from '@sveltejs/kit';

export const load = async () => {
	return {};
};

export const actions = {
	login: async ({ request }) => {
		const data = await request.formData();
		const liuid = data.get('liuid');
		const role = data.get('role');
		redirect(302, `/auth?liuid=${liuid}&role=${role}`);
	}
} satisfies Actions;
