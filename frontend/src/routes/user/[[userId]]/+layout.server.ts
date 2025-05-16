export const load = async ({ params, locals }) => {
	const userId = params.userId ?? locals.session.user.id;
	const user = await locals.client.User_GetUser({
		queries: {
			userId
		}
	});

	return {
		user
	};
};
