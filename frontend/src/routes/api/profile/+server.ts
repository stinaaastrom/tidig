import { json } from '@sveltejs/kit';

export const PUT = async ({ request, locals }) => {
	/*
    const id = url.searchParams.get('id') || '';
    const liuId = url.searchParams.get('liuId') || '';
    const name = url.searchParams.get('name') || '';
    const employmentRate = url.searchParams.get('employmentRate') || '';*/
	const data = await request.json();

	const { id, liuId, name, email, startDate, employmentPercentage } = data;

	if (!id || !liuId || !name || !employmentPercentage || !email || !startDate) {
		return json({ error: 'Missing required query parameter' }, { status: 400 });
	}
	try {
		await locals.client.User_UpdateUser({
			id: id,
			liuId: liuId,
			name: name,
			email: email,
			startDate: startDate,
			employmentPercentage: employmentPercentage
		});
		return json({ message: `Updated user profile. liuId: ${liuId}` });
	} catch (error) {
		console.error('Error updating user profile:', error);
		return json({ message: 'Error updating user profile' }, { status: 500 });
	}
};
