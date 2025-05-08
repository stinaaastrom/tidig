import { TIMEZONE } from '$lib';
import { getNumberParam } from '$lib/state.svelte.js';
import { today } from '@internationalized/date';

export const load = async () => {
	const year = getNumberParam('year', today(TIMEZONE).year);
	return {
		year
	};
};
