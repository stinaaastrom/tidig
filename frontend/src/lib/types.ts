type User = {
	id: string; // format: jakto054, 5 letters + 3 digits
	name: string;
};

type TaskStatus = 'active' | 'archived';

type Task = {
	name: string;
	members: User[];
	activity: string; // string of numbers, eg "1234567890"
	status: TaskStatus;
	created: Date; // date of creation
};

type ReportedTime = {
	date: Date; // date of reporting
	time: number; // time in seconds
};

type TaskTimes = {
	month: number; // month of reporting
	year: number; // year of reporting
	task: Task;
	reportedTime: ReportedTime[];
};

type Theme = 'light' | 'dark' | 'default';

export type { Task, User, TaskStatus, ReportedTime, TaskTimes, Theme };
