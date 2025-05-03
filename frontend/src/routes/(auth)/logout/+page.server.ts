export const load = async ({ cookies }) => {
	cookies.delete('session_id', { path: '/' });
	return {};
};
