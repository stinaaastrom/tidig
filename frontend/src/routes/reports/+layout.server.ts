import { TIMEZONE } from '$lib';
// import { getNumberParam } from '$lib/params/server';
import { today } from '@internationalized/date';

export const load = async ({ url }) => {
	// const year = getNumberParam('year', today(TIMEZONE).year);
	const year = Number(url.searchParams.get('year')) || today(TIMEZONE).year;
	const todaysDate = today(TIMEZONE);
	return {
		year,
		today: todaysDate
	};
};
