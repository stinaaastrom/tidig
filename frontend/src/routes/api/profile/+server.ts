import { json } from '@sveltejs/kit';

export const PUT = async ({ request, locals, url }) => {
    /*
    const id = url.searchParams.get('id') || '';
    const liuId = url.searchParams.get('liuId') || '';
    const name = url.searchParams.get('name') || '';
    const employmentRate = url.searchParams.get('employmentRate') || '';*/
    const data = await request.json();

    const { id, liuId, name, employmentPercentage } = data;
    console.log(id);
    console.log(name);
    console.log(employmentPercentage);
    console.log(liuId);

    if (!id || !liuId || ! name || !employmentPercentage) {
        return json({ error: 'Missing required query parameter' }, { status: 400 });
    }
    try {
        await locals.client.User_UpdateUser({
            id: id,
            liuId: liuId,
            name: name,
            employmentPercentage: employmentPercentage
        });
        return json({ message: `Updated user profile. liuId: ${liuId}` });
    } catch (error) {
        console.error('Error updating user profile:', error);
        return json({ message: 'Error updating user profile' }, { status: 500 });
    }
};
