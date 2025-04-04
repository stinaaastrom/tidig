import type { TaskStatus } from '$lib/types';

export type Task = {
	id: number;
	activity: string;
	name: string;
	members: string[];
	startDate: Date;
	status: TaskStatus;
};
