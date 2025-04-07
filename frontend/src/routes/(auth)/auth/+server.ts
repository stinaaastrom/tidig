import { redirect } from '@sveltejs/kit';
import { BACKEND_URL } from '$env/static/private';

export const GET = async ({ url, request, cookies }) => {
	const liuid: string = url.searchParams.get('liuid') ?? '';
	const role: string = url.searchParams.get('role') ?? 'user';

	if (liuid == null) redirect(302, '/login');

	const response = await fetch(`${BACKEND_URL}/login?liuid=${liuid}&role=${role}`, {
		credentials: 'include',
		headers: {
			Cookie: request.headers.get('Cookie') || ''
		}
	});

	console.log(response);

	const setCookieHeaders = response.headers.getSetCookie();
	setCookieHeaders.forEach((header) => {
		const { name, value, options } = parseSetCookieHeader(header);
		const decodedValue = decodeURIComponent(value);
		cookies.set(name, decodedValue, options);
	});

	redirect(302, '/');
};

function parseSetCookieHeader(header: string) {
	const parts = header.split(';').map((p) => p.trim());
	const [name, value] = parts[0].split('=').map((s) => s.trim());

	return {
		name,
		value,
		options: {
			path: '/'
			// Add any other cookie options you need
		}
	};
}
