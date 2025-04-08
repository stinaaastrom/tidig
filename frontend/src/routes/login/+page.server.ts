export const load = async ({ request, url }) => {
	const liuid: string = url.searchParams.get('liuid') ?? '';
	const response = await fetch(`http://localhost:5142/login?liuid=${liuid}`, {
		headers: {
			credentials: 'include',
			Cookie: request.headers.get('Cookie') || ''
		}
	});

	console.log(response);

	return {};
};
