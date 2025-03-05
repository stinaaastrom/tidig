import type { PageServerLoad } from './$types';
import type { Actions } from './$types';

type WeatherForecast = {
	date: string;
	temperatureC: number;
	summary: string;
	temperatureF: number;
};

type Report = {
	time: string;
};

export const load = (async () => {
	// let reports: Report[] = [{ time: '01:02' }, { time: '08:15' }, { time: '15:24' }];
	// let res = await fetch('http://127.0.0.1:5142/reports');
	// let reports: Report[] = await res.json();
	return { };
}) satisfies PageServerLoad;

export const actions = {
	report: async ({ request }) => {
		let formData: FormData = await request.formData();

		let body = {
			time: formData.get('time')
		};

		console.log(body);

		// let res = await fetch('http://127.0.0.1:5142/report', {
		// 	method: 'POST',
		// 	headers: { 'Content-Type': 'application/json' },
		// 	body: JSON.stringify(body)
		// });

		// console.log(res);

		return { success: true };
	}
} satisfies Actions;
