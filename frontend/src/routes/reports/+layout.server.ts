import { today } from '@internationalized/date';

export const load = async ({ url }) => {
	const year = Number(url.searchParams.get('year')) || today('Europe/Stockholm').year;
	return {
		year
	};
};
