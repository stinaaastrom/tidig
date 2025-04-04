export const load = async ({ request, url, cookies }) => {
	const liuid: string = url.searchParams.get('liuid') ?? '';

	const response = await fetch(`http://localhost:5142/login?liuid=${liuid}`, {
		credentials: 'include',
		headers: {
			Cookie: request.headers.get('Cookie') || ''
		}
	});

	console.log(response);

	const setCookieHeaders = response.headers.getSetCookie();
	setCookieHeaders.forEach((header) => {
		const { name, value, options } = parseSetCookieHeader(header);
		console.log({ name, value, options });
		console.log('Cookie bytes:', Array.from(new TextEncoder().encode(value)).join(','));
		console.log('Cookie base64:', btoa(value));
		const decodedValue = decodeURIComponent(value);
		cookies.set(name, decodedValue, options);
	});

	return {};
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
